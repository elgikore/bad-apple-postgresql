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
    Cols TEXT;
    Frame_Num TEXT;
    I INT := 0;
    Sql TEXT;
BEGIN
    FOR Frame IN (SELECT Frame_Data FROM Bad_Apple_Frame_Table) LOOP
        SELECT string_agg(
            format('col%s INT PATH ''$.col%s''', colNum, colNum),
            ', '
        )
        INTO Cols
        FROM generate_series(0, 239) AS g(colNum);

        Frame_Num := format('frame%s', I);


        Sql := format('SELECT * FROM json_table(%L::jsonb, ''$[*]'' COLUMNS (%s))', Frame, Cols);

        RAISE NOTICE 'SQL: %', sql;
        QUERY EXECUTE sql;
        
        I := I + 1;
    END LOOP;
END;
$$ LANGUAGE plpgsql;

ROLLBACK; -- In case something goes wrong

SELECT * FROM Bad_Apple_Frame_Table;