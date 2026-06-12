CREATE PROCEDURE spTransaction1
AS
BEGIN
    BEGIN TRANSACTION
    BEGIN TRY
    UPDATE TableA SET Name = 'Anurag From Transaction 1' 
    WHERE Id = 101

    WAITFOR DELAY '00:00:10'

    UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
    WHERE Id = 1001

    -- If both the update statements are succeeded.
        -- Then there is no Deadlock. 
    -- So commit the transaction.
    COMMIT TRANSACTION
    SELECT 'Transaction Completed Successfully'   
  END TRY
  BEGIN CATCH
       -- Check if the error is deadlock error
         IF(ERROR_NUMBER() = 1205)
         BEGIN
        SELECT 'Deadlock Occurred. The Transaction has failed. Please retry'
    END
         -- Rollback the transaction
         ROLLBACK TRANSACTION
  END CATCH
END


CREATE PROCEDURE spTransaction2
AS
BEGIN
    BEGIN TRANSACTION
    BEGIN TRY
    UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
    WHERE Id = 1001
    
    WAITFOR DELAY '00:00:10'
  
    UPDATE TableA SET Name = 'Anurag From Transaction 2' 
    WHERE Id = 101

    -- If both the update statements are succeeded.
        -- Then there is no Deadlock. 
    -- So commit the transaction.
    COMMIT TRANSACTION
    SELECT 'Transaction Completed Successfully'  
  END TRY
  BEGIN CATCH
    -- Check if the error is deadlock error
         IF(ERROR_NUMBER() = 1205)
         BEGIN
        SELECT 'Deadlock Occurred. The Transaction has failed. Please retry'
    END
         -- Rollback the transaction
         ROLLBACK TRANSACTION
  END CATCH
END