-- Create Employee Table
CREATE TABLE Employee
(
  ID INT PRIMARY KEY,
  Name VARCHAR(50),
  Gender VARCHAR(50),
  DOB DATETIME,
  DeptID INT
)
GO

-- Populate the Employee Table with test data
INSERT INTO Employee VALUES(1, 'Pranaya', 'Male','1996-02-29 10:53:27.060', 1)
INSERT INTO Employee VALUES(2, 'Priyanka', 'Female','1995-05-25 10:53:27.060', 2)
INSERT INTO Employee VALUES(3, 'Anurag', 'Male','1995-04-19 10:53:27.060', 2)
INSERT INTO Employee VALUES(4, 'Preety', 'Female','1996-03-17 10:53:27.060', 3)
INSERT INTO Employee VALUES(5, 'Sambit', 'Male','1997-01-15 10:53:27.060', 1)
INSERT INTO Employee VALUES(6, 'Hina', 'Female','1995-07-12 10:53:27.060', 2)
GO

/*
-- Stored Procedure without with encryption option
CREATE Procedure sp_GetEmployeeDetailsById
(
  @ID INT
)
AS
BEGIN
  SELECT  Name, Gender, CAST(DOB AS DATE) AS DOB 
  FROM   Employee 
  WHERE   ID = @ID
END
*/

/* With Encryption option, the definition of the stored procedure is hidden and cannot be viewed by anyone.
-- Stored Procedure with encryption option
ALTER Procedure sp_GetEmployeeDetailsById
(
  @ID INT
)
WITH ENCRYPTION
AS
BEGIN
  SELECT Name, Gender, CAST(DOB AS DATE) AS DOB 
  FROM Employee 
  WHERE ID = @ID
END
*/

/* With Recompile option
ALTER Procedure sp_GetEmployeeDetailsById
(
  @ID INT
)
WITH RECOMPILE
AS
BEGIN
  SELECT Name, Gender, CAST(DOB AS DATE) AS DOB 
  FROM Employee 
  WHERE ID = @ID
END
*/

/*
SELECT * FROM SYSCOMMENTS WHERE ID = OBJECT_ID('sp_GetEmployeeDetailsById')
sp_helptext sp_GetEmployeeDetailsById

*/