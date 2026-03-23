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


DROP FUNCTION expand_bad_apple_frames();
CREATE OR REPLACE FUNCTION expand_bad_apple_frames()
RETURNS TABLE (
    col0 int, col1 int, col2 int, col3 int, col4 int,
    col5 int, col6 int, col7 int, col8 int, col9 int,
    col10 int, col11 int, col12 int, col13 int, col14 int,
    col15 int, col16 int, col17 int, col18 int, col19 int,
    col20 int, col21 int, col22 int, col23 int, col24 int,
    col25 int, col26 int, col27 int, col28 int, col29 int,
    col30 int, col31 int, col32 int, col33 int, col34 int,
    col35 int, col36 int, col37 int, col38 int, col39 int,
    col40 int, col41 int, col42 int, col43 int, col44 int,
    col45 int, col46 int, col47 int
) AS $$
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
        FROM generate_series(0, 47) AS g(colNum);

        Frame_Num := format('frame%s', I);


        Sql := format('SELECT * FROM json_table(%L::jsonb->''%s'', ''$[*]'' COLUMNS (%s))', Frame, Frame_Num, Cols);

        RAISE NOTICE 'SQL: %', sql;
        RETURN QUERY EXECUTE Sql;
        
        I := I + 1;
    END LOOP;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM expand_bad_apple_frames();

ROLLBACK; -- In case something goes wrong

SELECT * FROM Bad_Apple_Frame_Table;