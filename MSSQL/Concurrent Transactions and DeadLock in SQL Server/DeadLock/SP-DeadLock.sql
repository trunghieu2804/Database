-- Stored Procedure 1
CREATE PROCEDURE spTransaction1
AS
BEGIN
  BEGIN TRANSACTION
  UPDATE TableA SET Name = 'Anurag From Transaction 1' 
  WHERE Id = 101

  WAITFOR DELAY '00:00:10'

  UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
  WHERE Id = 1001
  COMMIT TRANSACTION
END

-- Stored Procedure 2
CREATE PROCEDURE spTransaction2
AS
BEGIN
  BEGIN TRANSACTION
  UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
  WHERE Id = 1001

  WAITFOR DELAY '00:00:10'

  UPDATE TableA SET Name = 'Anurag From Transaction 2' 
  WHERE Id = 101
  COMMIT TRANSACTION
END