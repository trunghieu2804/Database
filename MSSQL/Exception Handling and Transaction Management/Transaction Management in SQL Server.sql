--Create Product table
CREATE TABLE Product
(
    ProductID INT PRIMARY KEY,
    Name VARCHAR(40),
    Price INT,
    Quantity INT
)
 GO

-- Populate Product Table with test data
INSERT INTO Product
VALUES(101, 'Product-1', 100, 10)
INSERT INTO Product
VALUES(102, 'Product-2', 200, 15)
INSERT INTO Product
VALUES(103, 'Product-3', 300, 20)
INSERT INTO Product
VALUES(104, 'Product-4', 400, 25)

 /*
 Scenario 1:
    BEGIN TRANSACTION
    
    INSERT INTO Product VALUES(110,'Product-10',600, 30)
    INSERT INTO Product VALUES(110,'Product-10',600, 30)

    IF(@@ERROR > 0)
    BEGIN
        Rollback Transaction
    END
    ELSE
    BEGIN
        Commit Transaction
    END
 */