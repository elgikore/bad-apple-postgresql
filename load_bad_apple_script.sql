DO $$
BEGIN
    IF current_database() <> 'myDatabaseName' THEN
        RAISE EXCEPTION 'This script can only be run on myDatabaseName.';
    END IF;

    IF inet_server_addr() IS NOT NULL AND inet_server_addr() NOT IN ('127.0.0.1', '::1') THEN
        RAISE EXCEPTION 'This script can only be run on localhost.';
    END IF;
END $$;



DROP TABLE IF EXISTS Bad_Apple_Frame_Table;

CREATE TABLE Bad_Apple_Frame_Table (
    Frame_Id SERIAL PRIMARY KEY,
    Col CHAR(1)
);

SELECT inet_server_addr()::text;



INSERT INTO Bad_Apple_Frame_Table(Frame_Id, Col) VALUES (0, 'A');

INSERT INTO Bad_Apple_Frame_Table(Col) VALUES ('A');
SELECT * FROM Bad_Apple_Frame_Table;
