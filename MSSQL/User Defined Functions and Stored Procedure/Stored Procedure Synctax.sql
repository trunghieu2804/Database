CREATE PROCEDURE spAddNumber(
	@No1 INT= 100, 
	@No2 INT,
	@Result int OutPut)
AS
BEGIN
  --DECLARE @Result INT
  SET @Result = @No1 + @No2
  PRINT 'The SUM of the 2 Numbers is: '+ CAST(@Result AS VARCHAR)
END

-- Executing the above procedure:
Declare @Result int
EXEC spAddNumber 3200, 25, @Result output; print @Result;
EXEC spAddNumber @No1=200, @No2=25, @Result=@Result output; print @Result;
EXEC spAddNumber @No1=DEFAULT, @No2=25, @Result=@Result output; print @Result;
EXEC spAddNumber @No2=25, @Result=@Result output; print @Result;