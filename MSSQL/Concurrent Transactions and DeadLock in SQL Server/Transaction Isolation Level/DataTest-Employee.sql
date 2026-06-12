-- Create Employee table
CREATE TABLE Employees
(
    Id INT PRIMARY KEY,
    Name VARCHAR(100),
    Gender VARCHAR(10)
)
Go

-- Insert some dummy data
INSERT INTO  Employees VALUES(1001,'Anurag', 'Male')
INSERT INTO  Employees VALUES(1002,'Priyanka', 'Female')
INSERT INTO  Employees VALUES(1003,'Pranaya', 'Male')
INSERT INTO  Employees VALUES(1004,'Hina', 'Female')