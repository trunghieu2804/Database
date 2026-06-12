/* Problem */

-- Transaction 1
BEGIN TRANSACTION
UPDATE TableA SET Name = 'Anurag From Transaction1' WHERE Id = 101

WAITFOR DELAY '00:00:15'

UPDATE TableB SET Name = 'Priyanka From Transaction1' WHERE Id = 1001
COMMIT TRANSACTION

-- Transaction 2
BEGIN TRANSACTION
UPDATE TableB SET Name = 'Priyanka From Transaction2' WHERE Id = 1001

WAITFOR DELAY '00:00:15'

UPDATE TableA SET Name = 'Anurag From Transaction2' WHERE Id = 101
Commit Transaction