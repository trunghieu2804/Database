CREATE TABLE Customer(
 [CustomerID] INT NOT NULL,
 [CustomerCode] VARCHAR(20) NOT NULL,
 [CustomerName] VARCHAR(50) NOT NULL
)
GO

INSERT INTO Customer VALUES (1, 'CUS_101', 'David')
INSERT INTO Customer VALUES (4, 'CUS_104', 'Taylor')
INSERT INTO Customer VALUES (6, 'CUS_106', 'Smith')
INSERT INTO Customer VALUES (3, 'CUS_103', 'Sara')
INSERT INTO Customer VALUES (5, 'CUS_105', 'Pam')
INSERT INTO Customer VALUES (2, 'CUS_102', 'John')

/*
Scenario 1:
CREATE UNIQUE NONCLUSTERED INDEX IX_Customer_Code ON Customer(CustomerCode ASC);
SELECT * FROM Customer WHERE CustomerCode = ‘CUS_101’;

Scenario 2:
CREATE UNIQUE CLUSTERED INDEX IX_Customer_ID ON Customer(CustomerID ASC);
SELECT * FROM Customer WHERE CustomerCode = ‘CUS_101’;

Scenario 3:
DROP INDEX Customer.IX_Customer_Code;
CREATE UNIQUE NONCLUSTERED INDEX IX_Customer_Code ON Customer(CustomerCode ASC) INCLUDE (CustomerID, CustomerName);
SELECT * FROM Customer WHERE CustomerCode = ‘CUS_101’;

*/
