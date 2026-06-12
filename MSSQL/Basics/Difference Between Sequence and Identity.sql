CREATE TABLE Employees
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50),
    Gender NVARCHAR(10)
)

-- sequence
Drop Sequence SequenceObject;
CREATE SEQUENCE [dbo].[SequenceObject]
START WITH 1
INCREMENT BY 2
MINVALUE 1
MAXVALUE 10
CYCLE

Select NEXT VALUE for [dbo].[SequenceObject]
SELECT * FROM sys.sequences WHERE name = SequenceObject



-- Step 1
CREATE TABLE Customers
(
    CustomerId INT PRIMARY KEY,
    CustomerName NVARCHAR(50),
    Gender NVARCHAR(10)
)

CREATE TABLE Users
(
    UserId INT PRIMARY KEY,
    UserName NVARCHAR(50),
    Gender NVARCHAR(10)
)

--Step 2
INSERT INTO Customers VALUES
   (NEXT VALUE for [dbo].[SequenceObject], 'Pranaya', 'Male')
INSERT INTO Customers VALUES
   (NEXT VALUE for [dbo].[SequenceObject], 'Mitali', 'Female')

INSERT INTO Users VALUES
   (NEXT VALUE for [dbo].[SequenceObject], 'Asish', 'Male')
INSERT INTO Users VALUES
   (NEXT VALUE for [dbo].[SequenceObject], 'Priyanka', 'Female')
INSERT INTO Users VALUES
   (NEXT VALUE for [dbo].[SequenceObject], 'Sambit', 'Male')

-- Step 3
SELECT * FROM Customers
SELECT * FROM Users