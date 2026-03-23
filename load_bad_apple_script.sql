-- Must only be in localhost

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
    Frame_Data JSONB
);

DO $$
DECLARE
    Frame TEXT;
BEGIN
    FOR Frame IN (SELECT Frame_Data FROM Bad_Apple_Frame_Table) LOOP
        RAISE NOTICE '%', Frame;
    END LOOP;
END;
$$ LANGUAGE plpgsql;

ROLLBACK; -- In case something goes wrong