/* Problem */
-- Transaction 1
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION;
-- T1 reads the quantity of 'Laptop'
SELECT Quantity FROM Products WHERE ProductID = 1;

-- Transaction takes 15 seconds
  WAITFOR DELAY '00:00:15'

-- T1 reads the quantity of 'Laptop' again
SELECT Quantity FROM Products WHERE ProductID = 1;
COMMIT TRANSACTION;

-- Transactions 2
BEGIN TRANSACTION;
-- T2 updates the quantity of 'Laptop'
UPDATE Products SET Quantity = 5 WHERE ProductID = 1;
COMMIT TRANSACTION;

/* Solution */
-- Transaction 1
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION

  SELECT Quantity FROM Products WHERE ProductID =1

  -- Delay the Transaction for 5 seconds
  WAITFOR DELAY '00:00:05'

  UPDATE Products SET Quantity = 150  WHERE ProductID =1
  SELECT Quantity FROM Products WHERE ProductID =1
COMMIT TRANSACTION

-- Transaction 2
SET TRANSACTION ISOLATION LEVEL SNAPSHOT;
BEGIN TRANSACTION

  SELECT Quantity FROM Products WHERE ProductID =1

  -- Delay the Transaction for 7 seconds
  WAITFOR DELAY '00:00:07'
  UPDATE Products SET Quantity = 120  WHERE ProductID =1

  SELECT Quantity FROM Products WHERE ProductID =1
COMMIT TRANSACTION