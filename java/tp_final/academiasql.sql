USE aulajava;
GO

CREATE TABLE tbalunos (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    nome     VARCHAR(100),
    idade    INT,
    peso     REAL,
    altura   REAL,
    objetivo VARCHAR(100)
);
GO

SELECT * FROM aulajava.dbo.tbalunos;