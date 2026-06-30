# MSSQL

Transact-SQL (T-SQL) is an extension of SQL which is used in SQL Server.


To know used disk space: `sp_spaceused Employee`

## SQL Server – Basics

1. Connecting to SQL Server using SQL Server Management Studio
2. Creating Altering and Deleting Database in SQL Server
3. Creating Altering and Deleting Tables in SQL server

4. SQL Server Data Types
    - Note: Instead of text, ntext and image data type, We use varchar(max), nvarchar(max) and varbinary(max) data types in latest versions SQL Server.

    1. Integer data types

    2. Decimal data types
        - Decimal (P, S): P-precision, S-Scale. Default: `Decimal (18, 0)`
        - Numeric (P, S): Default: `Numeric (18, 0)`
            + Precision (P): maximum number of digits (1 to 38). Default: 18
            + Scale (S): maximum number of decimal digits. Default: 0
                - EX: 786.321 --> P:6, S:3

        - Decimal Data Type Size: 
            ```
            Precision | Stored Memory
            1-9       | 5 bytes
            10-19     | 9 bytes
            20-28     | 13 bytes
            29-38     | 17 bytes
            ```

    3. Money / currency data types
        ```
        Data Type   | Range                                 | Stored Memory
        Small Money | -2.147.483.648 to 2.147.483.647       | 4 bytes
        Money       | -9.223.372.036.854.775.808 to ...5807 | 8 bytes
        ```

    4. Date and Time data types: 3 types
        ```
        Date:     YYYY/MM/DD
        Time:     hh:mm:ss.ms
        DateTime: YYYY/MM/DD hh:mm:ss.ms
        ```

    5. Character data types: 2 types
        1. **Non Unicode data types**: char (Size), varchar(size/max), Text
        2. **Unicode data types**: nchar(size), nvarchar(size), ntext

        - **Char (size)**: fixed length 
            + maximum length: 1 to **8000 bytes**. 
            + 1 byte for 1 character.
            + Disadvantages: memory wastage because size cannot be changed at runtime.

        - **Varchar (size/max)**: variable-length
            + dynamic data type
            + maximum length: 1 to **8000 bytes**

        - **Text**: old version data type, similar to `varchar(max)`.

        - **nchar(Size)**: fixed-length, 2 bytes per single character, maximum length 4000 bytes.
        - **Nvarchar(size/max)**: variable-length, 2 bytes per single character, maximum length 4000 bytes.
        - **ntext**: old version data type, similar to *nvarchar(max)*.

    6. Binary data types: three types
        - These data types are used to store image files, audio files, and video files into a database location.

        1. Binary(size): fixed-length data type, maximum length **8000 bytes**, store binary format information (0, 1).
        2. Varbinary(size/max): variable-length data type, maximum length **8000 bytes** (can store 2GB information)
        3. Image data type: old version data type, similar to varbinary data type.

    7. Boolean Type: `value of 1, 0, or NULL`

    8. Special data types
        1. Sql_varient data type: old version data type
        2. XML data type: store XML file information
        3. SQL Server Cursor Data Type
            - The cursor is an object data type that will allocate a reference memory on the server-side for storing temporary table information.

        4. Timestamp Datatype in SQL Server: 8 bytes
        5. Unique identifier: 16-byte GUID, `newid()` SQL function

5. Constraints in SQL Server
    1. types of SQL Server Constraints: 
        - **Default Constraint**
        - **NOT NULL** constraint
        - **PRIMARY KEY** constraint
        - **FOREIGN KEY** constraint.

        - **UNIQUE KEY** constraint: `NAME VARCHAR(30) UNIQUE`, `Id INT CONSTRAINT cid_unique UNIQUE`, `CONSTRAINT cid_unique UNIQUE(Id)`
        - **CHECK KEY** constraint: `Entered_date DATETIME NOT NULL CHECK(Entered_date <= CURRENT_TIMESTAMP)`

    2. **Check Constraint** in SQL Server
        - The Check Constraint is used to enforce **domain integrity**. 
        - **Domain integrity** ensures that the values going to store in a column must follow some defined rules such as range, type, and format.

6. Primary Key in SQL Server: `PRIMARY KEY`
    1. What are the differences between the primary key and unique key in SQL Server?
        - The primary key creates a **unique clustered index** whereas the unique key creates a **unique non-clustered index** on the column.
        - the primary key column **doesn’t allow NULL values** whereas the unique key column allows **only one NULL value**.

7. Foreign Key in SQL Server: `FOREIGN KEY REFERENCES PrimaryTable(ID)`
    ```
    Alter table [Person] 
    Add constraint Person_GenderID_FK FOREIGN KEY (GenderID) references Gender(ID)

    Inline table:
        GenderId INT FOREIGN KEY REFERENCES Gender(ID)
    ```

8. Primary Key and Foreign key Relationship Between Multiple Tables in SQL Server

9. Cascading Referential Integrity Constraint in SQL Server
    - The **Cascading Referential Integrity Constraints** in SQL Server are the **foreign key constraints** that tell SQL Server to perform certain actions whenever a user attempts to **delete or update a primary key** to which an existing foreign keys point.

    - What are the Actions Performed By SQL Server?
        - `SET NULL`
        - `CASCADE`
        - `SET DEFAULT`: default value of FK
        - `NO ACTION`: Default Action. The action dinied and rolled back. An Error message will be raised.

10. Identity Column in SQL Server: `IDENTITY [(seed,increment)]`
    - Syntax: `IDENTITY [(seed,increment)]`
        - seed: default 1, starting value

    1. How to explicitly supply Values for Identity Column in SQL Server? `SET Identity_Insert Person ON`
    2. How to Reset the Identity Column Value in SQL Server? `DBCC CHECKIDENT(TableName, RESEED, 0)`
        ```
        SET Identity_Insert Person OFF
        DBCC CHECKIDENT(TableName, RESEED, 0)
        ```
    3. How we will get the last generated identity column value in SQL Server?
        ```
        Select SCOPE_IDENTITY()
        Select @@IDENTITY
        Select IDENT_CURRENT('Person')
        ```

11. Sequence Object in SQL Server
    1. How To Improve the Performance of Sequence Object in SQL Server? **Cache option**
        ```
        CREATE SEQUENCE [dbo].[SequenceObject]
        START WITH 1
        INCREMENT BY 1
        CACHE 10
        ```

12. Difference Between Sequence and Identity in SQL Server
    - The Identity property is a column property meaning it is tied to the table, whereas the sequence is a user-defined database object and it is not tied to any specific table meaning its value can be shared by multiple tables.

    1. The Identity Property of a column is available from SQL Server 2000 whereas the Sequence object is available from SQL Server 2012. 
        - Identity cannot be controlled by application code whereas Sequence can be controlled by application code.

    2. If any column is marked as Identity then we cannot insert data into this column directly.
        - In that case, we must first turn off the Identity of the column whereas a Sequence object does not depend on the table so we can insert any value in the column.

    3. We cannot get the value of an Identity column before inserting a record whereas we can get the value of the next Sequence number for a Sequence Object before inserting a record.

    4. We can reseed an Identity property but we cannot change the step size whereas we can alter the Seed as well as the Step size of a Sequence object at any time.

    5. The sequence is used to generate a database-wide sequential number whereas the identity column is tied to a table.

13. Select Statement in SQL Server
    ```
    SELECT [ ALL | DISTINCT ]
    [TOP (top_value) [ PERCENT ] [ WITH TIES ] ]
    expressions
    FROM tables
    [WHERE conditions]
    [GROUP BY expressions]
    [HAVING condition]
    [ORDER BY expression [ ASC | DESC ]];
    ```

## SQL Server – Clauses

1. Types of Clauses in SQL Server
    1. Where (Filtering the records in a table)
    2. Order by clause (sorting the records in ascending or descending order)
    3. Top n clause (Fetching top n records)
    4. Group by clause (Grouping a set of rows)
    5. Having Clause (Filtering the data like where clause)

## SQL Server – Operators

- Classification of operators:
    1. Assignment operator
    2. Arithmetic operator
    3. Comparison operator
    4. Logical operator
    5. Set operator: UNION, UNION ALL, INTERSECT, EXCEPT Operators

1. Assignment Operator in SQL Server
    - assignment operator (=)
    - `SELECT FirstColumn = ‘abcd’, SecondColumn = ID FROM Employee;`
    - Compound Assignment Operators in SQL Server: +=, *=, /=, -=, %=

2. Arithmetic Operators in SQL Server
    - `+ (Addition Operator), – (Minus Operator), * (Multiplication Operator), / (Division Operator), % (Modulo Operator)`
    
    1. Arithmetic Operations on String Values in SQL Server
    2. Arithmetic Operations on Date Values: +, - operators. *,/ operators not valid.
        - `SELECT GETDATE() + 1`

3. Comparison Operators in SQL Server: *>,<, >=, <=, != or <>*; Return *TRUE, FALSE, or UNKNOWN*

4. Logical Operators in SQL Server: *AND, OR, NOT*; Return *TRUE, FALSE, or UNKNOWN*

5. IN, BETWEEN, and LIKE Operators in SQL Server
    - Special operators: BETWEEN, NOT BETWEEN, IN, NOT IN, LIKE, NOT LIKE, EXISTS, SOME, ANY, ALL
    
    1. Understanding the WildCard Characters: **%, _, [], [^]**
        - %: any no of characters in the expression
            + `SELECT * FROM Employee WHERE Name LIKE ‘P%A’`: start P, end A

        - _: a single character in the expression
            + `SELECT * FROM Employee WHERE Name LIKE ‘___’`: 3 chars

        - []: indicates a set of characters in the expression
            + `SELECT * FROM Employee WHERE Name LIKE'[J, H, K, U]%’`: starts with J, H, K, U characters
            + `LIKE'[A-Z]%’`
            
        - [^]: any single character, not within the specified range

6. ALL Operator in SQL Server
    ```
    Select [ Column_name... | expression1]
    From [table_name]
    Where expression2 comparision_operator {all|any|some} (subquery)
    ```

7. ANY Operator in SQL Server
8. SOME Operator in SQL Server

9. EXISTS Operator in SQL Server

10. UNION and UNION ALL Operators in SQL Server
11. EXCEPT Operator in SQL Server
12. INTERSECT Operator in SQL Server

13. Differences Between UNION, EXCEPT, and INTERSECT Operators in SQL Server

## SQL Server – JOINS: Inner/Left/Right/Full/Cross join

- SQL Server Joins are classified into Two types:
    1. ANSI format JOINS
    2. NON-ANSI format JOINS

- **ANSI format joins** classified into three types
    1. Inner join

    2. Outer join: three types
        1. Left outer join
        2. Right outer join
        3. Full outer join

    3. Cross join

- **NON-ANSI format joins** classified into four types
    1. EQUI join
    2. NON-EQUI join
    3. SELF-join
    4. Natural Join

## SQL Server – Indexes

- The goal of the index is to make the search operation faster.
- How does index make your search operation faster? Indexes create **Balanced Tree (B-Tree) Structure**.

1. Indexes in SQL Server

    1. How will the database engine retrieve the data from a table in SQL Server?
        1. **Table scan**
        2. **Index Scan/Seek**

    2. Understanding the **Balanced Tree (B-Tree)** in SQL Server
        - In the B-Tree structure, the data is divided into three sections i.e. **Root Node**, **Non-Leaf Nodes**, and **Leaf Nodes**.

        - Example: range 1 to 50
            ```
            Root Node:                              [30,50]
            Non-leaf Nodes:         [10,30]                     [40,50]
            Leaf Nodes:     [1,...,10]  [11,...,30]   [31,...,40]   [41,...,50]
            ```

    3. What is an Index in SQL Server?
        - improve the performance of search operations
        - maintains a separate table called the **index table**.
        - maximum of 1000 indexes (1 Clustered Index plus 999 Non-Clustered Index).

    4. When SQL Server uses Indexes? **Where, Order By**
        - The SQL Server uses indexes of a table provided that the select or update or delete statement contained the **WHERE** clause and moreover the where condition column must be an indexed column. 
        - If the select statement contains an **ORDER BY** clause then also the indexes can be used.

        - Note: When SQL Server is searching for information under the database, first it will verify the best execution plan for retrieving the data and uses that plan which can be either a full-page scan or an index scan.

    5. Syntax
        ```
        CREATE [UNIQUE] [CLUSTERED/ NON-CLUSTERED] INDEX <INDEX NAME> ON <TABLE NAME> (<COLUMN LIST>)

        To see the index: sp_helpindex Employee
        To drop an index: Drop index Employee.IX_Employee_Id
        ```

    6. Types of indexes in SQL Server: two types
        1. **Clustered index**: **clustered table, actual table, Index table**
            - defines the order in which the data is physically stored in a table.
            - the leaf node store the actual data.
            - a table can have only one clustered index.
            - the primary key column creates a clustered index by default.
            - a table has a clustered index then that table is called a **clustered table**.

        2. **Non-Clustered index**
            - the arrangement of data in the **index table** will be different from the arrangement of data in the **actual table**.
            - The data is stored in one place and the index is stored in another place.
            - the index will have pointers to the storage location of the **actual data**.

2. Clustered Index in SQL Server

3. Non-Clustered Index in SQL Server
    1. Understanding the Non-Clustered Index in SQL Server with Examples
    
    2. What is the difference between clustered and non-clustered indexes in SQL Server?
        1. We can create only one clustered index per table whereas we can create more than one non-clustered index per table in SQL Server.

        2. In the clustered index, the leaf node actually holds the data and in the case of a non-clustered index, the leaf node actually points to the leaf node of a clustered index or points to the heap table if the table does not have any clustered index.

        3. The SQL Server Clustered Index determines the order in which the data is physically stored in a table and hence does not require additional disk space whereas a Non-Clustered Index in SQL Server is stored separately from the actual table, so additional disk space is required.

    3. When should we create indexes on a table in SQL Server?
        - We need to create indexes on table columns provided those columns are frequently used **where conditions** or **order by clause** in a select query.

        - It is not advised to create an index on each and every column because a number of indexes can degrade the performance of the database also. This is because every modification we make to the data should be reflected in all the index tables.

    4. Which Index is faster, Clustered or Non-Clustered Index?
        - The Clustered Index is slightly faster than the Non-Clustered Index.
        - This is because, in the case of the clustered index, the leaf node actually holds the actual data.
        - In the case of a Non-Clustered Index, the leaf node actually points to the leaf node of clustered index or to the heap table and hence there is an extra look-up from the Non-Clustered Index to the actual table (leaf node of a clustered index or heap table) to fetch the actual data.

4. How Index impacts DML Operations in SQL Server
    - when your table has too many indexes, then you have too many **page splits** which affect the performance of your application.

    - Suppose you modify any data using the Update or you delete some data using the Delete statement, then the updated information needs to be updated in the **leaf node of all the indexes** (i.e. in the index table) where the data has been changed. 
    - Indexes can help us to search and locate the data faster. However, too many indexes in a table can actually hurt the performance of DML operations. So, you need to use the indexes properly to balance the performance.

5. SQL Server **Unique Index**: **Unique Constraints** will create *Unique non-clustered Index*
    - When we create a **PRIMARY KEY constraint** in SQL Server, a **unique clustered index** on the column or columns is automatically created if a clustered index on the table does not already exist.
    - When we create a **UNIQUE constraint** in SQL Server, a **unique non-clustered index** is created automatically to enforce a UNIQUE constraint by default.

    - We cannot create a **UNIQUE constraint** or a **UNIQUE index** in SQL Server on an existing table if the table contains duplicate values in the key columns.

6. Index in GROUP BY Clause in SQL Server
    1. the Algorithm used by SQL Server to group the data
        1. The first one is the **hash algorithm** which will aggregate the input records into a **temporary hash table**. Once all the input records are processed, then the hash table is returned as the result.
        
        2. The second algorithm is the **sort/group algorithm** which will first sort all the input data by the grouping key so that the rows of each group follow each other in immediate succession. Afterward, the database just needs to aggregate them.

        - Both algorithms need to materialize an intermediate state.
        - Note: the **sort/group algorithm** can use an index to avoid the sort operation, thus enabling a pipelined group by.

    2. What is a **Covering query**? The requested column data can simply be returned from the index.

7. **Advantages and Disadvantages of Indexes** in SQL Server
    1. advantages of using Indexes:
        1. Searching For Records: 
            - Optimize performance for Select, Delete, Update statements.
            - To update or delete a row, the SQL server needs to first find that row, and the index can help in searching and finding that specific row quickly which ultimately improves the performance of the query.

        2. Sorting Records

        3. Grouping Records

        4. Maintaining a Unique Column

    2. Disadvantages of Indexes:
        1. Additional Disk space: **EXEC sp_spaceused Employee**
        2. Insert, Update and delete statement become Slow

        3. A Disadvantage to **Clustered Indexes**
            - If we update a record and change the value of an indexed column in a clustered index, the database might need to move the entire row into a new position to keep the rows in sorted order. This behavior essentially turns an update query into a DELETE followed by an INSERT, with an obvious decrease in performance. 

## SQL Server – Built-in Functions: `./MSSQL/Built-in%20Functions/`

1. Built-in String Functions in SQL Server
    - ASCII(Character_Expression), CHAR(Integer_Expression) - (0-255)
    - LTRIM(Character_Expression), RTRIM
    - LOWER(Character_Expression), UPPER
    - REVERSE(‘Any_String_Expression’)
    - LEN(String_Expression), LEN('AB ') --> 3
    - LEFT(Character_Expression, Integer_Expression), LEFT(‘ABCDE’, 3) --> ABC
        + Right(...)
    - CHARINDEX(‘Expression_To_Find’, ‘Expression_To_Search’, ‘Start_Location’)
    - SUBSTRING(‘expression’, ‘Start’, ‘Length’)

2. **OVER Clause** in SQL Server
    - used with **PARTITION BY** to break up the data into partitions.

    - Syntax:
    ```SQL
    <function> OVER (
        [PARTITION BY clause]
        [ORDER BY clause]
        [ROWS or RANGE clause]
    )

    Built-in functions: COUNT(), SUM(), MAX(), ROW_NUMBER(), RANK(), DENSE_RANK(), AVG(), MIN(), etc.
    EX: COUNT (Department) OVER (PARTITION BY Department) 

    ```

3. **Row_Number Function** in SQL Server: SQL Server 2005

    Syntax:
    ```sql
    ROW_NUMBER()
        OVER (
            [PARTITION BY value_expression, ...[n]]
            order_by_clause
        )
    ```

4. **Rank and Dense_Rank Function** in SQL Server: from SQL Server 2005, Dense_Rank() not skip any ranks VS Rank()
    - used to return sequential numbers starting from 1 based on the ordering of rows imposed by the ORDER BY clause.
    
    - Syntax:
    ```sql
    RANK()
        OVER (
            PARTITION_BY_Clause
            ORDER_BY_Clause
        )
    ```

    - Real use case: **find the nth highest salary**

## User Defined Functions and Stored Procedure

0. What is the Difference Between Functions and Procedures in SQL Server?
    1. A function must return a value, it is mandatory whereas a procedure returning a value is optional.
    2. The procedure can have parameters of both input and output whereas a function can have only input parameters.
    3. In a procedure, we can perform Select. Update, Insert and Delete operations whereas function can only be used to perform select operations.
        - It cannot be used to perform Insert, Update, and Delete operations that can change the state of the database.
    
    4. A procedure provides the options to perform Transaction Management, Error Handling, etc whereas these operations are not possible in a function.
    5. We call a procedure using **EXECUTE/ EXEC** command whereas a function is called by using **SELECT** command only.
    6. From a procedure, we can call another procedure or a function whereas from a function we can call another function but not a procedure.
    7. User-Defined Functions can be used in the SQL statements anywhere in the **WHERE/HAVING/SELECT** section where as Stored procedures cannot be.

1. Stored Procedure in SQL Server
    1. Why do we need a Stored Procedure in SQL Server? 
        - Performance better because bypassed Syntax Checked and used Cached Plan
        
        - Three steps to execute a statement: 
            + First Time: Query -> Syntax Checked (1) --> Plan Selected (2) --> Query Execution (3)
            + Next Time: Query -> Plan Selected from Cached (1) --> Query Execution

    2. Syntax:
        ```sql
        Create/Alter Procedure ProcedureName (
            @Param1 DataType,
            @Param2 DataType,
            @Result DataType OUTPUT
        )
        As
        Begin
            Procedure Body
        End

        Exec/Execute ProcedureName @Param1=1, @Param2=3

        View SP text:
            sp_helptext ProcedureName

        Drop proc ProcedureName
        ```

2. SQL Server *Stored Procedure Return Value*: `Return synctax`, but limit single value return

3. SQL Server **Temporary Stored Procedure**
    1. What are **Temporary Stored Procedures** in SQL Server? 
        - the stored procedures which are not stored permanently in a database.
        - Two Types: 
            1. Private/Local Temporary Stored Procedure: syntax **# prefix**
            2. Public/Global Temporary Stored Procedure: syntax **## prefix**

    2. What is the use of Temporary Stored Procedure?
        - The Temporary Stored Procedures are useful when you are connecting to the earlier versions of SQL Server that do not support the reuse of execution plans for Transact-SQL statements or batches.

4. SQL Server Stored Procedure with Encryption and Recompile Attribute
    1. Some useful system-defined stored Procedure in SQL Server
        1. **sp_help**: alternative **ALT+F1** key
            - used to view the information of a stored procedure or database objects (tables, views, triggers)

        2. **sp_helptext**: alternative **Sys.syscomments system table**
            - used to view text of function and procedures

        3. **Sp_depends**
            - used to see the dependency object of a stored procedure or database objects (table, view).

    2. SQL Server Stored Procedure **Encryption and Recompile Attribute**:
        1. With Encryption Attribute in SQL Server Stored Procedure

        2. With Recompiled Attribute in SQL Server Stored Procedure
            - Whenever a procedure is compiled for the first time it prepares the best execution plan according to the current state of the database. Then it executes that query plan when the procedure is called.

            - Forcing a procedure for recompilation and prepared the execution plan is required when the database undergoes significant changes to its data or structure.

            - Another reason to force a procedure to recompile is if at all the tables are added with new indexes from which the procedure might be benefited forcing for recompilation is very important because we cannot wait until the server is restarted for preparing a new query plan.

5. **Scalar Valued Function** in SQL Server 
    - Two types of functions: System Defined Function and User-Defined Function
    - Three types of **User-Defined Function**
        1. Scalar Valued Functions: returns only a single value
        2. Inline Table-Valued Functions
        3. Multi-Statement Table-Valued Functions

    - Syntax:
        ```
        Create Function FunctionName (
            @Param1 DataType,
            @Param2 DataType
        )
        Returns <Return Attribute DataType>
        As 
        Begin
            -- Function Body
            Return <Return DataType>
        End

        Execute Function:
            Select dbo.<FunctionName>(Values)
        ```

6. **Inline Table Valued Function** in SQL Server: **Return type as Table**
    - Syntax:
        ```
        Create Function FunctionName (
            @Param1 DataType,
            @Param2 DataType
        )
        Returns Table
        As 
        Begin
            -- Function Body
            Return (Select_Statement)
        End

        Execution:
            SELECT * FROM FN_GetStudentDetailsByID(2)
        ```

7. **Multi Statement Table Valued Function** in SQL Server

8. Encryption and Schema Binding Option in SQL Server Functions
    - The SCHEMABINDING option specifies that the function is bound to the database objects that it references. 
    - So, when the SCHEMABINDING option is specified the database object cannot be modified in any way that would affect the function definition.

9. Deterministic and Non-Deterministic Functions in SQL Server: `SQUARE(), Power(), Sum(), AVG(), and Count() vs GetDate()` 

## Exception Handling and Transaction Management

- `@@TRANCOUNT`

1. Transaction Management in SQL Server
2. Types of Transactions in SQL Server
    - Three types:
        1. Auto Commit Transaction Mode (default)
        2. Implicit Transaction Mode
        3. Explicit Transaction Mode
    
    ```
    SET IMPLICIT_TRANSACTIONS ON
    ```

3. Nested Transactions in SQL Server
    - Outer Commit vs Inner Commit: only the outer commit transaction commits the transaction.
    - What are SavePoints in SQL Server? `SAVE TRANSACTION SavePoint1; ROLLBACK TRANSACTION SavePoint1;`

4. ACID Properties in SQL Server
    - Atomicity, Consistency, Isolation, Durability.
    1. Atomicity Property of a Transaction in SQL Server
        - ensures that either all the DML Statements (i.e. insert, update, delete) inside a transaction are completed successfully or all of them are rolled back.

    2. Consistency Property of a Transaction in SQL Server
        - ensures that the database data is in a consistent state before the transaction started and also left the data in a consistent state after the transaction is completed.

    3. Isolation Property of a Transaction in SQL Server
        - ensures that the intermediate state of a transaction is invisible to other transactions. 
        - The Data modifications made by one transaction must be isolated from the data modifications made by all other transactions. 
        - Most databases use locking to maintain transaction isolation.

    4. Durability Property of a Transaction in SQL Server
        - ensures that once the transaction is successfully completed, then the changes it made to the database will be permanent.
        - Even if there is a system failure or power failure or any abnormal changes, it should safeguard the committed data.

5. Exception Handling in SQL Server
    1. What Happens in SQL Server when an Exception Occurred?
        - In SQL Server, whenever an exception occurred, it displays the exception message and then continues the program execution. But in programming languages such as C#, Java, C++, etc. whenever an exception occurred then the program execution terminates abnormally on the line where the exception occurred.

    2. **@@Error** System Function in SQL Server
    3. Predefined Error Terms in SQL Server
        - *Message 8134 (Error Number), Level 16(SEVERITY Level), State 1 (state), Divide by Zero error encountered (Error Message)*

        1. Error Number: predefined errors below 50000, errors defined by the user above or equal 50000
        2. Error Message
        3. Severity Level: the importance of the error which can be ranging between 0 to 24
            - 0 to 9: are not serves which can be considered as information or status messages.
            - 10 to 16:  Indicates these errors can be created by the user.
            - 17 to 19: Indicates these are software errors that cannot be corrected by the user must be reported to the system administrator.
            - 20 to 24: Indicates fatal errors and if these errors occur they can damage the system or database. So here the connection immediately terminates with the database.

        4. Error State

        - Note: We can find the information of all predefined errors under the table “Sys Messages”

6. **RaiseError** and **@@ERROR** Function in SQL Server
    - `RAISERROR(‘Error Message’, ErrorSeverity, ErrorState)`

7. How to Raise Errors Explicitly in SQL Server
    1. Raiserror Statement: `Raiserror (errorid/errormsg, SEVERITY, state)[with log]`
    2. throw Statement (new feature of SQL Server 2012): `Throw errorid, errormsg, state`

8. Exception Handling Using Try Catch in SQL Server

## Views and Triggers in SQL Server

## Concurrent Transactions and DeadLock in SQL Server

- Lock types: range lock, shared lock, exclusive lock, row versioning

1. Concurrency Problems in SQL Server

    1. **Different Types of Concurrency Problems in SQL Server**
        1. Lost Updates
            - Occurs when two or more transactions retrieve the same row for updating, and the last transaction to commit overwrites changes made by the others, causing those changes to be lost.
            - This typically happens when transactions read a value, make changes based on that value, and then write the result back, all without locking the resource during the entire operation.

        2. Dirty Reads
            - This happens when a transaction reads data that has not yet been committed by another transaction.
            - If the other transaction rolls back it changes or updates the data again. The first transaction will have read data that is considered never to have existed, leading to potential inconsistencies.

        3. Non-repeatable Reads
            - This occurs when a transaction reads the same row twice and gets a different value each time because another transaction has updated the row in between the two reads.
            - This can lead to inconsistencies within the same transaction because the same query yields different results at different times.

        4. Phantom Reads
            - Similar to non-repeatable reads, but in this case, the second read returns a set of rows that includes rows that were not visible in the first read due to insertion by another transaction.
            - This can affect operations like reports or calculations that expect a consistent set of data across reads.

    2. **How Do We Overcome the Concurrency Problems in SQL Server?**

        - To overcome the above Concurrency Problems, the SQL Server provides different types of **Transaction Isolation Levels** to balance concurrency problems and performance, depending on the application’s needs.

        1. Read Uncommitted
            - Allows dirty reads, but no locking is issued, so performance is not degraded. This level does not prevent any of the concurrency problems mentioned.

        2. Read Committed: shared lock
            - The default isolation level. It uses *shared locks* to prevent *dirty reads* but does not protect against *Lost Update*, *Non-Repeatable reads*, or *Phantom Reads*.

        3. Repeatable Read: exclusive lock 
            - Prevents Dirty Reads, Non-Repeatable Reads, and Lost Updates by placing locks on all data that is read during a transaction, ensuring that rows cannot be modified or deleted by other transactions until the current transaction completes.
            - This level does not prevent the Phantom Read concurrency problem.

        4. Serializable
            -The highest isolation level, which prevents dirty reads, non-repeatable reads, phantom reads, and lost updates by performing range locking.
            - This ensures that no other transactions can insert rows that would qualify for the queries of the current transaction.

        5. Snapshot
            - Provides a view of the database as it existed at the start of the transaction, effectively avoiding dirty reads, non-repeatable reads, and phantom reads without acquiring locks on read operations, thus offering high concurrency.

    - Choosing the lowest isolation level (i.e., Read Uncommitted) increases the number of concurrent transactions that can be executed at the same time, but the downside is that you may get all sorts of concurrency problems.

    - choose the highest isolation level (i.e., Serializable or Snapshot) will not get any concurrency problems. However, the downside is that it will reduce the number of concurrent transactions that can be executed at the same time if those transactions are working with the same data.

    - So, choosing the appropriate isolation level requires balancing the need for accuracy and consistency in data against the performance implications of the various locking strategies.

2. Dirty Read Concurrency Problem in SQL Server
3. Lost Update Concurrency Problem in SQL Server
4. Non-Repeatable Read Concurrency Problem
5. Phantom Read Problem in SQL Server

6. Snapshot Transaction Isolation Level in SQL Server
7. Read Committed Snapshot Isolation Level
8. Difference between Snapshot Isolation and Read Committed Snapshot

9. Deadlock in SQL Server
10. Deadlock Logging in SQL Server Error Log
    1. How to Find Deadlock Queries in SQL Server? some ways
        - One way, Enable Trace Flag in SQL Server: 
            ```sql
            --To enable the trace flag
            DBCC Traceon(1222, -1) 

            --To check the status of the trace flag
            DBCC TraceStatus(1222, -1) 

            --To disable the trace flag
            DBCC Traceoff(1222, -1)

            --To read the error log
            EXECUTE sp_readerrorlog 
            ```

11. SQL Server Deadlock Analysis and Prevention
12. Capturing Deadlocks using SQL Profiler
13. SQL Server Deadlock Error Handling

14. How to Find Blocking Queries in SQL Server
    1. How to identify all the active transactions which are not completed? `DBCC OpenTran`

## Advanced Concepts

1. Database Normalization in SQL Server
    - First Normal Form:
        - Primary Key is must
        - No Atomic values
        - No Repeating Groups

    - Second Normal Form:
        - No partial dependency on Primary key

    - Third Normal Form:
        - No Transitive dependency

2. Database De-Normalization in SQL Server
    1. Classification of Data:

        From the data perspective, we can classify the IT system into two classifications.

        1. **OLTP (Online Transaction Processing System)**: deal with regular transactions
        2. **OLAP (Online Analytical Processing System)**: not daily transaction operations

    2. Why we need de-normalization in SQL Server?
        - The main goal of the OLTP system is Data Manipulation whereas the main goal of the OLAP system is search and data analysis. 

    3. Why normalization is not suited for the OLAP system?

3. Star Schema vs Snow Flake Schema in SQL Server
    1. Four important terms: Dimension, Measures, Fact Table, and Dimension Table
        - **measures** are numbers and **dimensions** describe those numbers.
        - Measures are numbers that can be total sales, total products, total amounts, total customers.
        - Measures are mostly stored in the Fact table. Dimensions describe what these measures are actually.
        ```
        Dimensions          | Measures
                        --- | ---
        Product wise sales  | 50000 units
        Age wise sales      | $10000
        ```

    2. **Star Schema Design**: is the simplest database design technique for **OLAP systems**.
    3. **Snow Flake Schema Design**: 
        - The Snow Flake Schema design is very much similar to the Star Schema Design. 
        - The only difference is the Dimension tables are normalized.


4. How to Schedule Jobs in SQL Server using SQL Server Agent

5. How SQL Server Store and Manages Data Internally
    1. Understanding How SQL Server Store and Manages Data Internally: Primary Data File (MDF), Transaction Log File (LDF).
    2. How SQL Server Reads and Writes Data internally? **page 8kb**
        - SQL Server Pages type: 14 types
            + User Data: 
                - Data Page
            + Configuration Data: 
                - IAM (Index Allocation Map) page
                - Index Page

    3. Let us deep dive and see how this **8KB page** looks like

        1. How to know what kind of pages are used: **`DBCC(dbName, tableName, -1)`**
            - Database Console Command (DBCC): to know what kind of pages are used
                ```
                DBCC IND('TestDB', Employee, -1)
                ```

                ```sql
                DBCC IND(dbName, tableName, -1) 
                --> -1 specifies the page (Data page - 1, Index page, IAM page - 10)
                --> IND: index data
                --> Result: PageType 1->10, 1 Data page, 10 IAM page
                    PagePID, IAMPID: Page ID
                ```

        2. How to see the page internal data? **`DBCC Page(dbName, pageFID, pagePID, 1)`**

            ```sql
            DBCC TRACEON (3604); --To see all the details of the page on SSMS
            DBCC PAGE ('TestDB', 1, 232, 1);
            ```

            ```sql
            DBCC Page (dbName, pageFID, pagePId, viewType)
            --> viewType: 1-overall view, 3-detail view
            ```

            Three sections:
            1. **Page Header**: m_type, m_prevpage, m_nextpage, fix **96 bytes**
            2. **Data**: PRIMARY_RECORD - Record Type, m_freeCnt (total free bytes)
            3. **OFFSET Table** (Row Offset): takes **2 bytes** per each record
                - Row Offset indicates where exactly the record is stored.
                - Row Offset will take 2 Bytes per records

        3. Analyzing the Memory of SQL Server Data Page
            1. Add First Record
                ```SQL
                -- Table Employee with column EmployeeName CHAR(1000)
                INSERT INTO Employee VALUES ('Record1');
                ```

                ```txt
                Total page size (1 page)    = 8kb
                Total bytes                 = 8192 Bytes (8 * 1024 )
                Total Record Size           = 1000 bytes (1 x 1000)
                    - Number of records = 1
                    - Per Record size   = 1000 bytes (one column and its size is char (1000))
                ```

                - From Data section, `Record Size = 1007`, extra 7 bytes.
                    
                    Record Calculation:
                    ```txt
                    Total page size (1 page)    = 8kb
                    Total bytes                 = 8192 Bytes (8 * 1024 )
                    Total Record Size           = 1007 bytes (1 x 1000) 
                        - Number of records = 1
                        - Per Record size   = 1007 bytes (one column and its size is char (1000))
                    ```

                - Total bytes free: (8192 - 1105) 7087 bytes, **m_freeCnt** from Data section
                    
                    Page Calculation:
                    ```txt
                    Page Header:      96 (fixed)
                    Data Rows:        1007 (Total Record Size)
                    Row Offset:       2 (2 bytes per record, 1 * 2)

                    Total Consume:    1105
                    Total free bytes: 8192 - 1105 = 7087 bytes
                    ```

            2. Add second record
                ```sql
                -- Record calculation
                Total page size (1 page)    = 8kb
                Total bytes                 = 8192 Bytes (8 * 1024 )
                Total Record Size           = 2014 bytes
                    - Number of records = 2
                    - Per Record size   = 1007 bytes (one column and its size is char (1000))
                    
                
                -- Page calculation
                Page Header:      96 (fixed)
                Data Rows:        2014 (Total Record Size)
                Row Offset:       4 (2 bytes per record, 2 * 2)

                Total Consume:    2114
                Total free bytes: 8192 - 2114 = 6078 bytes
                ```

            3. What happens when the 8KB page size exceeds?

6. Change Data Capture in SQL Server
7. How to Implement PIVOT and UNPIVOT in SQL Server
8. Reverse PIVOT Table in SQL Server

## Performance Improvements in SQL Server Query

- Logical Operators vs Physical Operators: Inner Join vs Nested Loops/Merge Join
  - Display estimated execution plan (`Ctrl + L`)
  - Include actual execution plan (`Ctrl+M`)
  - [List of Logical/physical Operator]()

- Physical Read vs Logical Read: `Set Statistics IO ON`
  - Physical Read: read from physical file
  - Logical Read: read from cache

    ```sql
    -- To show Logical/physical read
    SET STATISTICS IO ON
    SELECT * FROM Employee  
    ```

- Estimated Execution Plan vs Actual Execution Plan

- Unique Key
- Table Scan vs Seek Scan
- RID (Row Identifier) - Non-Cluster Index, non-leaf node, heap vs Index data
- Covering Index: non-cluster index

1. Understand factors affect to Performance:

    1. What are **Logical Operators** vs **Physical Operators** in SQL Server?
        - Two types of Iterators or Operators in SQL Server.
            1. Logical Iterator/Operator: conceptual plan, ex: `inner join`
            2. Physical Iterator/Operator: actual plan, ex: `merge join` or `nested loops`

        1. How to know what are the logical and physical operators used for a given SQL Statement?
            - `Ctrl+L, Ctrl+M`: Display estimated/actual execution plan
            
        2. What happens when we execute a SQL Statement in SQL Server?

            - **SQL Query** --> **Parse** --> **Optimize** --> **Execute**

            - Step1: Parse
                - Check syntax
                - generates a **Query Processor Tree** that given to Optimizer.

            - Step2: Optimize
                - looks **Query Processor Tree**, checks what tables in SQL statement.
                - analyzes the data statistics:
                    - how many records or rows exist in the table?
                    - Is there any kind of primary key or composite primary key exists in the table?
                    - Does the table span more than one data page, etc.?
                - Depending upon the Query Processor Tree and Data Statistics, it generates the estimated query plan.
                    - And this **estimated plan** is fed to the **SQL Query Engine**.

            - Step3: Execute
                - The **actual plan** is generated and the query is executed.
                - Estimated Query plan vs Actual query plan

    2. **Physical Read** vs **Logical Read** in SQL Server: `Set Statistics IO ON`

        - When we fire the SQL Statements first time, it actually fires on the actual database i.e. the physical database.
            - SQL Server allocates some kind of memory for SQL cache.
            - when we fire the same SQL statement again, it will try to read the records from the SQL Cache.

        - **Physical read**: the data is read from the actual physical file
        - **Logical Read**: the data is read from the SQL Cache.

        1. How to measure Logical and Physical Read in SQL Server? **`Set Statistics IO ON`**

2. Performance Improvement using **Unique Keys**:
    1. Unique keys improve table scan performance and we saw how the logical reads are decreased when we created a unique key.

3. When to Choose Table Scan and when to choose Seek Scan
    1. Understanding the B-Tree structure: Root Node, Non-Leaf Node, and Leaf Node

4. How to Use Covering Index to **reduce RID lookup**: heap vs index data
    1. What are non-clustered indexes in SQL Server?
    2. How RID lookup degrade the performance of the SQL Query?
    3. How Covering Index helps us to reduce the RID Lookup performance issues?

5. Create Index on Proper Column to Improve Performance
    - **NOTE: Keep the index size as small as possible.**

    - Each data page Size: 8kb
    - MDF/LDF --> Extent (8 DP) --> Data page 1 (1...n, 8KB) --> Data Rows (Actual Data)

6. Performance Improvement using **Database Engine Tuning Advisor**
    - Step 1: Collect Workload -> use **SQL Server Profiler**
    - Step 2: Are the current indexes appropriate as per the workload? --> Tuning Adviser
    - Step 3: Update Index

## SQL Server - Connections: 32.767 (2**15)