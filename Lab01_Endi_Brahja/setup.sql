CREATE DATABASE StudentDB;
GO
USE StudentDB;
GO
CREATE TABLE Studentet (
    Id INT IDENTITY PRIMARY KEY,
    Emri NVARCHAR(50) NOT NULL,
    Mbiemri NVARCHAR(50) NOT NULL
);
INSERT INTO Studentet (Emri, Mbiemri) VALUES
    (N'Endi', N'Brahja'), (N'John', N'Doe'), (N'Filan', N'Fisteku');
GO
SELECT * FROM Studentet;