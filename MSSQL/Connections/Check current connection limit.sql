-- View the built-in maximum software limit
SELECT @@MAX_CONNECTIONS AS 'Max Allowed Connections';

-- View the active configuration setting
SELECT name, value, value_in_use 
FROM sys.configurations 
WHERE name = 'user connections';