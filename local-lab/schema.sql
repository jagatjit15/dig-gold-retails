PRAGMA journal_mode=WAL;
PRAGMA synchronous=FULL;
PRAGMA foreign_keys=ON;
BEGIN IMMEDIATE;
CREATE TABLE IF NOT EXISTS piece(
 id INTEGER PRIMARY KEY, name TEXT NOT NULL, mg INTEGER NOT NULL CHECK(mg>0),
 price INTEGER GENERATED ALWAYS AS ((mg*610000+500)/1000) STORED,
 sold INTEGER REFERENCES invoice(no)
);
CREATE TABLE IF NOT EXISTS invoice(
 no INTEGER PRIMARY KEY, request TEXT NOT NULL UNIQUE, payload TEXT NOT NULL,
 issued TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE IF NOT EXISTS movement(id INTEGER PRIMARY KEY REFERENCES piece, bill INTEGER NOT NULL REFERENCES invoice,snapshot TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS journal(bill INTEGER REFERENCES invoice, account TEXT, paise INTEGER, PRIMARY KEY(bill,account));
CREATE TABLE IF NOT EXISTS audit(bill INTEGER PRIMARY KEY REFERENCES invoice, actor TEXT);
CREATE TABLE IF NOT EXISTS outbox(bill INTEGER PRIMARY KEY REFERENCES invoice, event TEXT);
CREATE TABLE IF NOT EXISTS counter(n INTEGER NOT NULL);
INSERT INTO counter SELECT 100000 WHERE NOT EXISTS(SELECT 1 FROM counter);
CREATE TABLE IF NOT EXISTS settings(id INTEGER PRIMARY KEY CHECK(id=1), data TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS seeded(done INTEGER PRIMARY KEY);
WITH RECURSIVE seq(x) AS (SELECT 1 WHERE NOT EXISTS(SELECT 1 FROM seeded) UNION ALL SELECT x+1 FROM seq WHERE x<50000)
INSERT INTO piece(id,name,mg) SELECT x,
 CASE x%5 WHEN 1 THEN 'Lotus pendant' WHEN 2 THEN 'Temple bangle' WHEN 3 THEN 'Mira chain' WHEN 4 THEN 'Jasmine studs' ELSE 'Classic ring' END,
 CASE WHEN x=1 THEN 10000 ELSE 1500+(x*1273)%19000 END FROM seq;
WITH RECURSIVE seq(x) AS (SELECT 1 WHERE NOT EXISTS(SELECT 1 FROM seeded) UNION ALL SELECT x+1 FROM seq WHERE x<100000)
INSERT INTO invoice(no,request,payload) SELECT x,'seed-'||x,'{}' FROM seq;
INSERT OR IGNORE INTO seeded VALUES(1);
CREATE VIEW IF NOT EXISTS item AS SELECT id, json_object('id',id,'name',name,'mg',mg,'price',price,'sold',sold) data FROM piece;
CREATE VIEW IF NOT EXISTS receipt AS SELECT no,request,json_object('no',no,'issued',issued,'ids',json(payload),
 'lines',json((SELECT json_group_array(json(m.snapshot)) FROM movement m WHERE m.bill=invoice.no)),
 'total',(SELECT paise FROM journal WHERE bill=no AND account='cash')) data FROM invoice WHERE no>100000;
CREATE INDEX IF NOT EXISTS movement_bill ON movement(bill);
CREATE VIEW IF NOT EXISTS post AS SELECT request,payload FROM invoice WHERE 0;
CREATE TRIGGER IF NOT EXISTS checkout INSTEAD OF INSERT ON post BEGIN
 SELECT CASE WHEN length(NEW.request)<>36 OR json_type(NEW.payload)<>'array' OR json_array_length(NEW.payload) NOT BETWEEN 1 AND 40
 OR EXISTS(SELECT 1 FROM json_each(NEW.payload) WHERE type<>'integer')
 THEN RAISE(ABORT,'invalid') END;
 SELECT CASE WHEN EXISTS(SELECT 1 FROM invoice WHERE request=NEW.request AND payload<>NEW.payload)
 THEN RAISE(ABORT,'conflict') END;
 SELECT CASE WHEN EXISTS(SELECT 1 FROM invoice WHERE request=NEW.request) THEN RAISE(IGNORE) END;
 SELECT CASE WHEN (SELECT count(*) FROM piece WHERE sold IS NULL AND id IN(SELECT value FROM json_each(NEW.payload)))<>json_array_length(NEW.payload)
 THEN RAISE(ABORT,'unavailable') END;
 UPDATE counter SET n=n+1;
 INSERT INTO invoice(no,request,payload) SELECT n,NEW.request,NEW.payload FROM counter;
 INSERT INTO movement SELECT value,n,data FROM json_each(NEW.payload),counter,item WHERE item.id=value;
 UPDATE piece SET sold=(SELECT n FROM counter) WHERE id IN(SELECT value FROM json_each(NEW.payload));
 INSERT INTO journal SELECT n,'cash',sum(price) FROM piece,counter WHERE sold=n;
 INSERT INTO journal SELECT n,'sales',-paise FROM journal,counter WHERE bill=n AND account='cash';
 INSERT INTO audit SELECT n,'demo cashier' FROM counter;
 INSERT INTO outbox SELECT n,'receipt ready' FROM counter;
END;
CREATE INDEX IF NOT EXISTS sold_bill ON piece(sold);
COMMIT;
