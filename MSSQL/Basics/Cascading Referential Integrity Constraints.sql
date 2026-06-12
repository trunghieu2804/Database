-- Gender table
CREATE TABLE Gender 
( 
    Id     INT PRIMARY KEY, 
    Gender NVARCHAR(50) 
)

-- Insert some test data in Gender Table
Insert into Gender values (1, 'Male')
Insert into Gender values (2, 'Female')
Insert into Gender values (3, 'Unknown')

-- Person table
CREATE TABLE [Person](
  [Id] [int] PRIMARY KEY,
  [Name] [varchar](100) NOT NULL,
  [Email] [varchar](100) NOT NULL,
  [GenderID] [int] NULL
)

-- Add a foreign key reference using query
Alter table Person 
add constraint Person_GenderId_FK FOREIGN KEY (GenderId) references Gender(ID)

--Insert some test data in Person Table
Insert into Person values (1, 'abc', 'abc@gmail.com', 1)
Insert into Person values (2, 'pqr', 'pqr@gmail.com', 2)
Insert into Person values (3, 'xyz', 'xyz@gmail.com', 3)

/*
Scenario 1:
    CREATE TABLE [Person](
        [Id] [int] PRIMARY KEY,
        [Name] [varchar](100) NOT NULL,
        [Email] [varchar](100) NOT NULL,
        [GenderID] [int] CONSTRAINT FK_Person_GenderID FOREIGN KEY REFERENCES dbo.Gender(Id) 
        ON DELETE CASCADE 
        ON UPDATE CASCADE
    )

    --Insert some test data in Person Table
    Insert into Person values (1, 'abc','abc@gmail.com',1)
    Insert into Person values (2, 'pqr','pqr@gmail.com',2)
    Insert into Person values (3, 'xyz','xyz@gmail.com',3)

Test:
    Insert into Person values (4, 'pranaya','pranaya@g.com',4)  --Not Allowed
    DELETE FROM Gender WHERE Id = 2  -- Allowed
*/

/*
Scenario 2: Self Referential Integrity Constraint

CREATE TABLE Employee 
( 
    EmpID  INT CONSTRAINT EmpID_PK PRIMARY KEY, 
    Ename  VARCHAR(50) NOT NULL, 
    Job    VARCHAR(50), 
    ManagerID    INT CONSTRAINT ManagerID_FK REFERENCES Employee(EmpID), 
    Salary MONEY DEFAULT 3000 CONSTRAINT Salary_CK CHECK (Salary BETWEEN 5000 AND 15000) 
) 
*/