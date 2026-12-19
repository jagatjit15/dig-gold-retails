"""Disposable synthetic proof of the SQL contract. No production database access."""
import json
import sqlite3
import subprocess
import sys
import tempfile
import unittest
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

root = Path(__file__).parent
schema = (root / "schema.sql").read_text()
query = json.loads((root / "queries.json").read_text())

class Checkout(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.path = Path(temp.name) / "test.db"
        self.db = sqlite3.connect(self.path, isolation_level=None)
        self.addCleanup(self.db.close)
        self.db.executescript(schema)

    def sale(self, key=1, lines=(1,)):
        args = (str(key).zfill(36),json.dumps(lines))
        self.db.execute(query["post"],args)
        return json.loads(self.db.execute(query["result"],args[:1]).fetchone()[0])

    def test_retry_snapshot_and_conflict(self):
        receipt = self.sale()
        self.assertEqual(receipt["total"],6100000)
        self.db.execute("UPDATE piece SET name='Renamed',mg=10 WHERE id=1")
        self.assertEqual(self.sale(),receipt)
        with self.assertRaisesRegex(sqlite3.IntegrityError,"conflict"):
            self.sale(lines=[2])
        with self.assertRaisesRegex(sqlite3.IntegrityError,"unavailable"):
            self.sale(2,[1,2])
        self.assertIsNone(self.db.execute("SELECT sold FROM piece WHERE id=2").fetchone()[0])

    def test_abrupt_process_exit(self):
        child = """
import os, sqlite3, sys
db=sqlite3.connect(sys.argv[1],isolation_level=None)
db.execute('PRAGMA synchronous=FULL')
db.execute('BEGIN IMMEDIATE')
db.execute(sys.argv[2],('1'.zfill(36),'[1]'))
if sys.argv[3]=='after':
    db.commit()
os._exit(17)
"""
        for stage, count in [('before',0),('after',1)]:
            result=subprocess.run([sys.executable,'-c',child,str(self.path),query['post'],stage],timeout=15)
            self.assertEqual(result.returncode,17)
            self.assertEqual(self.db.execute("SELECT count(*) FROM receipt").fetchone()[0],count)
        self.assertEqual(self.sale()["no"],100001)
        self.assertEqual(self.db.execute("PRAGMA integrity_check").fetchone()[0],"ok")

    def test_late_failure(self):
        self.db.execute("CREATE TRIGGER fail BEFORE INSERT ON outbox BEGIN SELECT RAISE(ABORT,'fault'); END")
        with self.assertRaisesRegex(sqlite3.IntegrityError,"fault"):
            self.sale(lines=[1,2])
        for table in ("receipt","movement","journal","audit","outbox"):
            self.assertEqual(self.db.execute("SELECT count(*) FROM "+table).fetchone()[0],0)
        self.db.execute("DROP TRIGGER fail")
        self.assertEqual(self.sale(lines=[1,2])["no"],100001)
        self.assertEqual(self.db.execute("SELECT sum(paise) FROM journal").fetchone()[0],0)

    def test_invalid(self):
        for lines in ([],[0],[1,1],[50001],[True],["1"],[1.0],list(range(1,42))):
            with self.assertRaises(sqlite3.IntegrityError):
                self.sale(lines=lines)

    def test_race(self):
        def submit(k):
            conn=sqlite3.connect(self.path,isolation_level=None)
            try:
                conn.execute(query["post"],(str(k).zfill(36),"[1]"))
                return "sold"
            except sqlite3.IntegrityError as exc:
                return str(exc)
            finally:
                conn.close()
        with ThreadPoolExecutor(2) as pool:
            self.assertCountEqual(pool.map(submit,[1,2]),["sold","unavailable"])
        self.assertEqual(self.db.execute("SELECT count(*) FROM receipt").fetchone()[0],1)

if __name__ == "__main__":
    unittest.main()
