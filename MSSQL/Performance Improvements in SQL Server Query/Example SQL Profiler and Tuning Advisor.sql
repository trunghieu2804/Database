-- Create EmployeeDB database
CREATE DATABASE EmployeeDB
GO

USE EmployeeDB
GO

/*
Create Company table
*/
CREATE TABLE Company
(
   ID INT NOT NULL,
   CompanyCode INT NOT NULL,
   CompanyName VARCHAR(50) NOT NULL
)
GO

INSERT INTO Company VALUES (101, 100001, 'TEST1')
INSERT INTO Company VALUES (102, 100002, 'TEST2')
INSERT INTO Company VALUES (105, 100005, 'TEST3')
INSERT INTO Company VALUES (107, 100007, 'TEST4')
INSERT INTO Company VALUES (106, 100006, 'TEST5')
INSERT INTO Company VALUES (103, 100003, 'TEST6')
INSERT INTO Company VALUES (104, 100004, 'TEST7')


-- Create Employee table
CREATE TABLE Employee
(
   ID INT NOT NULL,
   EmployeeCode INT NOT NULL,
   EmployeeName VARCHAR(50) NOT NULL,
   EmployeeSalary INT NOT NULL
)
GO

-- Inserting data into Employee table
DECLARE @CODE INT;
DECLARE @Name VARCHAR(50);
DECLARE @ID INT;
DECLARE @Salary INT;
SET @CODE = 1000;
SET @ID = 1;
WHILE @CODE < 40000
BEGIN
   SET @Name = 'Name - ' + CAST(@ID AS VARCHAR(10))
   IF(@CODE < 5000)
   BEGIN
        SET @Salary = 10000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   ELSE IF(@CODE < 15000)
   BEGIN
        SET @Salary = 20000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   ELSE IF(@CODE < 25000)
   BEGIN
        SET @Salary = 30000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   ELSE IF(@CODE < 30000)
   BEGIN
        SET @Salary = 40000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   ELSE IF(@CODE < 35000)
   BEGIN
        SET @Salary = 50000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   ELSE
   BEGIN
       SET @Salary = 60000;
        INSERT INTO Employee VALUES(@ID, @CODE, @Name, @Salary);
   END
   SET @ID = @ID + 1
   SET @CODE = @CODE + 1
END;

-- SQL Query frequently used
SELECT * FROM Company WHERE ID = 105;
GO

SELECT * FROM Employee WHERE EmployeeCode = 30000;
GO

SELECT * FROM Employee WHERE EmployeeCode = 30000 AND EmployeeSalary = 50000;
GO