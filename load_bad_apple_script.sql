





DROP TABLE IF EXISTS Bad_Apple_Frame_Table;

CREATE TABLE Bad_Apple_Frame_Table (
    Frame_Id SERIAL PRIMARY KEY,
    Col CHAR(1)
);

SELECT inet_server_addr()::text;



INSERT INTO Bad_Apple_Frame_Table(Frame_Id, Col) VALUES (0, 'A');

INSERT INTO Bad_Apple_Frame_Table(Col) VALUES ('A');
SELECT * FROM Bad_Apple_Frame_Table;
