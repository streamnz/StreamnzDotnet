-- Initialize UserApi database
-- This script runs when the MySQL container starts for the first time

-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS userapi_dev CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Use the database
USE userapi_dev;

-- Create users table (this will be overridden by Entity Framework migrations)
-- But we can add some initial data or indexes here if needed

-- Grant permissions to the userapi user
GRANT ALL PRIVILEGES ON userapi_dev.* TO 'userapi'@'%';
FLUSH PRIVILEGES;

-- Show database status
SHOW DATABASES;
SELECT 'UserApi database initialized successfully!' as Status; 