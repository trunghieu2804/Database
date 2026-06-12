DECLARE @NoOfRows INT, @ID INT;
DECLARE @Name VARCHAR(20)
SET @NoOfRows = 10000;
SET @ID  = 1;

WHILE @NoOfRows <= 30000
BEGIN
   SET @Name = 'Name - ' + CAST(@ID AS VARCHAR(10))
   INSERT INTO Employee VALUES(@ID, @Name, @NoOfRows)
   SET @ID = @ID + 1
   SET @NoOfRows = @NoOfRows + 1
END;

/*
SET STATISTICS IO ON
SELECT * FROM Employee WHERE Code = 26640;
*/

/*
ALTER TABLE Employee ADD CONSTRAINT unique_code UNIQUE (Code);
*/