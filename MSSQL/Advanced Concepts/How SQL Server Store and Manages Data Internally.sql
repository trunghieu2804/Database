CREATE DATABASE TestDB;
GO

USE TestDB;
GO

CREATE TABLE Employee
(
  EmployeeName CHAR(1000)
)
GO

/*

Step 1:
INSERT INTO Employee VALUES ('Record1');

Step 2:
INSERT INTO Employee VALUES ('Record2');

Step 3:
INSERT INTO Employee VALUES ('Record3');
INSERT INTO Employee VALUES ('Record4');
INSERT INTO Employee VALUES ('Record5');
INSERT INTO Employee VALUES ('Record6');
INSERT INTO Employee VALUES ('Record7');
INSERT INTO Employee VALUES ('Record8');

Step 4:
INSERT INTO Employee VALUES ('Record9');

To know what kind of page?
    DBCC IND ('TestDB', Employee, -1)

To see the page internal data:
    DBCC TRACEON (3604);
    DBCC PAGE ('TestDB', 1, 314, 1)
*/