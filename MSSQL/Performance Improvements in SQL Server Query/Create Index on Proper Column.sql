/*
Use Case: Create Index on Proper Column To Improve Performance
*/

CREATE TABLE [Employee](
 [EmployeeID] INT NOT NULL,
 [EmployeeName] VARCHAR(50),
 [EmployeeCode] NUMERIC(18, 0) NOT NULL
)
GO

DECLARE @CODE NUMERIC(18, 0), @ID INT;
DECLARE @Name VARCHAR(20)
SET @CODE = 10000;
SET @ID = 1;
WHILE @CODE < 40000
BEGIN
   SET @Name = 'Name - ' + CAST(@ID AS VARCHAR(10))
   INSERT INTO Employee VALUES(@ID, @Name, @CODE)
   SET @ID = @ID + 1
   SET @CODE = @CODE + 1
END;

/*
Scenario 1: Creating Index on Numeric Datatype column
CREATE NONCLUSTERED INDEX IX_Employee_CODE ON Employee (EmployeeCode);

SELECT 
    t.NAME AS TableName,
    p.rows AS RowCounts,
    SUM(a.total_pages) AS TotalPages, 
    SUM(a.used_pages) AS UsedPages, 
    (SUM(a.total_pages) - SUM(a.used_pages)) AS UnusedPages
FROM 
    sys.tables t
INNER JOIN      
    sys.indexes i ON t.OBJECT_ID = i.object_id
INNER JOIN 
    sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
INNER JOIN 
    sys.allocation_units a ON p.partition_id = a.container_id
WHERE 
    t.NAME = 'Employee' 
    AND t.is_ms_shipped = 0
    AND i.OBJECT_ID > 255 
GROUP BY 
    t.Name, p.Rows
ORDER BY 
    t.Name
*/

/*
Scenario 2: Creating Index on Int Datatype column

DROP INDEX Employee.IX_Employee_CODE;
GO
CREATE NONCLUSTERED INDEX IX_Employee_ID ON Employee (EmployeeID);
*/