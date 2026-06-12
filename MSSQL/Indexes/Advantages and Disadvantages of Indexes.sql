-- Create Employee table
CREATE TABLE Employee
(
  ID INT PRIMARY KEY,
  FirstName VARCHAR(30),
  LastName VARCHAR(30),
  Salary INT,
  Gender VARCHAR(30),
  City VARCHAR(30),
  Dept VARCHAR(30)
)

-- Populate the Employee table with some test data
INSERT INTO Employee VALUES (1,'Pranaya', 'Rout', 4500, 'Male', 'Mumbai', 'IT')
INSERT INTO Employee VALUES (2,'Anurag','Mohanty', 2500, 'Male', 'Delhi', 'IT')
INSERT INTO Employee VALUES (3,'Priyanka','Dewgaan', 5500, 'Female', 'Hyderabad', 'HR')
INSERT INTO Employee VALUES (4,'Sambit', 'Satapathy', 3000, 'Male', 'Hyderabad', 'IT')
INSERT INTO Employee VALUES (5,'Preety', 'Tiwary', 6500, 'Female', 'Mumbai', 'HR')
INSERT INTO Employee VALUES (6,'Tarun', 'Mallick', 4000, 'Male', 'Delhi', 'IT')
INSERT INTO Employee VALUES (7,'Hina', 'Sharma', 5000, 'Female', 'Delhi', 'HR')


/* Advantage of Indexs

CREATE NONCLUSTERED INDEX IX_Employee_Salary ON Employee(Salary)

1. Searching For Records
    SELECT * FROM Employee WHERE Salary > 3000 AND Salary < 6000

    DELETE FROM Employee where Salary = 5500
    UPDATE Employee SET Salary = 8000 WHERE Salary = 6500

2. Sorting Records
    SELECT * FROM Employee ORDER BY Salary
    SELECT * FROM Employee ORDER BY Salary DESC

3. Grouping Records
    CREATE NONCLUSTERED INDEX IX_Employee_Dept ON Employee (Dept)
    SELECT Dept, COUNT(Dept) AS EmployeeCount FROM Employee GROUP BY Dept

4. Maintaining a Unique Column
    CREATE UNIQUE INDEX IDX_Employee_FirstName On Employee (FirstName)

*/

/* Disadvantages of Index
1. Additional Disk space
    EXEC sp_spaceused Employee

2. Insert, Update and delete statement become Slow

3. A Disadvantage to Clustered Indexes
*/
