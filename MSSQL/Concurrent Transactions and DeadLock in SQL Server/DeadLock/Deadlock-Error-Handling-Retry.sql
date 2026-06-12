-- Transaction 1
ALTER PROCEDURE spTransaction1
AS
BEGIN
    -- Declare and initialize the required variables
    DECLARE @ErrorMessage NVARCHAR(2000) = '';
    DECLARE @Iteration INT = 0;
    DECLARE @IterationLimit INT = 2;

    -- Begin the iteration using WHILE loop
    -- Conditions for iteration
    -- @ErrorMessage IS NOT NULL --null indicates successful execution
    -- @Iteration < @IterationLimit -- do not exceed iteration limit
    WHILE(@ErrorMessage IS NOT NULL AND @Iteration < @IterationLimit)    
  BEGIN
        -- First Increment the iteration counter by 1
        SET @Iteration += 1;

        -- Attempt to execute the transaction
        BEGIN TRANSACTION
        BEGIN TRY
      UPDATE TableA SET Name = 'Anurag From Transaction 1' 
      WHERE Id = 101

      WAITFOR DELAY '00:00:05'

      UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
      WHERE Id = 1001

      -- Capture the error message
      SET @ErrorMessage = ERROR_MESSAGE()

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
            -- Notify if iteration limit is reached
            IF @Iteration = @IterationLimit
         BEGIN
                SELECT 'Iteration reached; last error: ' + @ErrorMessage
            END
        END
       -- Rollback the transaction
       ROLLBACK TRANSACTION
    END CATCH
    END
END

-- Transaction 2
ALTER PROCEDURE spTransaction2
AS
BEGIN
    -- Declare and initialize the required variables
    DECLARE @ErrorMessage NVARCHAR(2000) = '';
    DECLARE @Iteration INT = 0;
    DECLARE @IterationLimit INT = 2;

    -- Begin the iteration using WHILE loop
    -- Conditions for iteration
    -- @ErrorMessage IS NOT NULL --null indicates successful execution
    -- @Iteration < @IterationLimit -- do not exceed iteration limit
    WHILE(@ErrorMessage IS NOT NULL AND @Iteration < @IterationLimit)    
  BEGIN
        -- First Increment the iteration counter by 1
        SET @Iteration += 1;

        -- Attempt to execute the transaction
        BEGIN TRANSACTION
        BEGIN TRY
      UPDATE TableB SET Name = 'Priyanka From Transaction 2' 
      WHERE Id = 1001
    
      WAITFOR DELAY '00:00:05'
  
      UPDATE TableA SET Name = 'Anurag From Transaction 2' 
      WHERE Id = 101

      -- Capture the error message
      SET @ErrorMessage = ERROR_MESSAGE()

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
            -- Notify if iteration limit is reached
            IF @Iteration = @IterationLimit
         BEGIN
                SELECT 'Iteration reached; last error: ' + @ErrorMessage
            END
        END
       -- Rollback the transaction
       ROLLBACK TRANSACTION
    END CATCH
    END
END