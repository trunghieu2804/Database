CREATE TABLE tblOrder
(
    Id INT,
    CustomerId INT,
    ProductId Varchar(100),
    ProductName VARCHAR(50)
)
GO

--
DECLARE @i int = 0
WHILE @i < 1000 
BEGIN
    SET @i = @i + 1
    IF(@i < 100)
    Begin
        INSERT INTO tblOrder VALUES (@i, 1, 'Product - 10120', 'Laptop')
    END
    ELSE IF(@i < 200)
    Begin
        INSERT INTO tblOrder VALUES (@i, 3, 'Product - 1020', 'Mobile')
    End
    Else if(@i < 400)
    Begin
        INSERT INTO tblOrder VALUES (@i, 2, 'Product - 101', 'Desktop')
    End
    Else if(@i < 600)
    Begin
        INSERT INTO tblOrder VALUES (@i, 3, 'Product - 707', 'Pendrive')
    End
    Else if(@i < 800)
    Begin
        INSERT INTO tblOrder VALUES (@i, 2, 'Product - 999', 'HD')
    End
    Else if(@i < 1000)
    Begin
        INSERT INTO tblOrder VALUES (@i, 1, 'Product - 100', 'Tablet')
    End
END

/*
Run 1: CTRL + L, sp_spaceused tblOrder

    SELECT * FROM tblOrder WHERE ProductId = 'Product - 101';
    -- Display Estimated Execution Plan (Ctrl + L)

Run 2:
    CREATE NONCLUSTERED INDEX IX_tblOrder_ProductId
    ON dbo.tblOrder (ProductId)
    INCLUDE ([Id],[CustomerId],[ProductName])
    GO

Run 3: Index Suggestion if missing
    SELECT * FROM tblOrder WHERE CustomerId = 3 and ProductName = 'Pendrive';

    CREATE NONCLUSTERED INDEX IX_tblOrder_CustomerId_ProductName 
    ON tblOrder(CustomerId ASC, ProductName DESC)
    INCLUDE ([Id],[ProductId]);
*/