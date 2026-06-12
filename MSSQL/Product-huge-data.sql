CREATE TABLE Product(
 [ID] INT NOT NULL,
 [Name] VARCHAR(50),
 [Code] INT NOT NULL
)
GO

DECLARE @NoOfRows INT, @ID INT;
DECLARE @Name VARCHAR(20)
SET @NoOfRows = 10000;
SET @ID  = 1;
WHILE @NoOfRows < 40000
BEGIN
   SET @Name = 'Product - ' + CAST(@ID AS VARCHAR(10))
   INSERT INTO Product VALUES(@ID, @Name, @NoOfRows)
   SET @ID = @ID + 1
   SET @NoOfRows = @NoOfRows + 1
END;

/*
SELECT * FROM Product WHERE Code = 28391;

CREATE CLUSTERED INDEX IX_Product_Code ON Product(Code ASC);

CTRL + L
SET STATISTICS IO ON
SELECT * FROM Product WHERE Code = 28391;
*/