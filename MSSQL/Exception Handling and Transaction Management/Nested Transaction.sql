BEGIN TRANSACTION T1
      INSERT INTO Customer VALUES (10, 'Code_10', 'Ramesh')
      INSERT INTO Customer VALUES (11, 'Code_11', 'Suresh')

      BEGIN TRANSACTION T2
            INSERT INTO Customer VALUES (12, 'Code_12', 'Priyanka')
            INSERT INTO Customer VALUES (13, 'Code_13', 'Preety')   
            PRINT @@TRANCOUNT  -- Here TRANCOUNT value 2

      COMMIT TRANSACTION T2 -- This does not physically commit
      PRINT @@TRANCOUNT -- Here TRANCOUNT value 1

COMMIT TRANSACTION T1 -- This does a physically commit
PRINT @@TRANCOUNT -- Here TRANCOUNT value 0