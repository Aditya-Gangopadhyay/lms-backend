-- ============================================
-- 1. CREATE DATABASE 
-- ============================================
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'lmsdb')
BEGIN
    CREATE DATABASE lmsdb;
END
GO

USE lmsdb;
GO

-- ============================================
-- 2. CREATE TABLES
-- ============================================

-- User Table
IF OBJECT_ID('dbo.[user]', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.[user](
        user_id BIGINT IDENTITY(1,1) PRIMARY KEY,
        role NVARCHAR(50) DEFAULT NULL,
        user_name NVARCHAR(100) DEFAULT NULL,
        is_delete BIT DEFAULT 0
    );
END
GO

-- Leave Type Table
IF OBJECT_ID('leave_type', 'U') IS NULL
BEGIN
    CREATE TABLE leave_type
    (
        leave_type_id BIGINT IDENTITY(1,1) PRIMARY KEY,
        type NVARCHAR(50),
        is_delete BIT DEFAULT 0
    );
END
GO

-- Leave Status Table
IF OBJECT_ID('leave_status', 'U') IS NULL
BEGIN
    CREATE TABLE leave_status
    (
        leave_status_id BIGINT IDENTITY(1,1) PRIMARY KEY,
        status NVARCHAR(50) NOT NULL
    );
END
GO

-- User Leave Table
IF OBJECT_ID('user_leave', 'U') IS NULL
BEGIN
    CREATE TABLE user_leave
    (
        user_leave_id BIGINT IDENTITY(1,1) PRIMARY KEY,
        user_id BIGINT NOT NULL,
        leave_type_id BIGINT NOT NULL,
        start_date DATETIME DEFAULT NULL,
        end_date DATETIME DEFAULT NULL,
        reason NVARCHAR(200) DEFAULT NULL,
        leave_status_id BIGINT NOT NULL,
        comment NVARCHAR(100) DEFAULT NULL,
        is_delete BIT DEFAULT 0,

        CONSTRAINT FK_user_leave_user 
        FOREIGN KEY (user_id) REFERENCES dbo.[user](user_id),

        CONSTRAINT FK_user_leave_leave_type 
        FOREIGN KEY (leave_type_id) REFERENCES leave_type(leave_type_id),

        CONSTRAINT FK_user_leave_leave_status 
        FOREIGN KEY (leave_status_id) REFERENCES leave_status(leave_status_id)
    );
END
GO

-- User Leave Balance Table
IF OBJECT_ID('user_leave_balance', 'U') IS NULL
BEGIN
    CREATE TABLE user_leave_balance
    (
        id BIGINT IDENTITY(1,1) PRIMARY KEY,
        user_id BIGINT NOT NULL,
        leave_type_id BIGINT NOT NULL,
        balance BIGINT,

        CONSTRAINT FK_user_leave_balance_user 
        FOREIGN KEY (user_id) REFERENCES dbo.[user](user_id),

        CONSTRAINT FK_user_leave_balance_leave_type 
        FOREIGN KEY (leave_type_id) REFERENCES leave_type(leave_type_id)
    );
END
GO

-- ============================================
-- 3. SEED DATA (IDEMPOTENT)
-- ============================================

-- Leave Types
IF NOT EXISTS (SELECT 1 FROM leave_type WHERE type = 'Sick')
INSERT INTO leave_type (type) VALUES ('Sick');

IF NOT EXISTS (SELECT 1 FROM leave_type WHERE type = 'Casual')
INSERT INTO leave_type (type) VALUES ('Casual');

IF NOT EXISTS (SELECT 1 FROM leave_type WHERE type = 'Earned')
INSERT INTO leave_type (type) VALUES ('Earned');


-- Leave Status
IF NOT EXISTS (SELECT 1 FROM leave_status WHERE status = 'Pending')
INSERT INTO leave_status (status) VALUES ('Pending');

IF NOT EXISTS (SELECT 1 FROM leave_status WHERE status = 'Approved')
INSERT INTO leave_status (status) VALUES ('Approved');

IF NOT EXISTS (SELECT 1 FROM leave_status WHERE status = 'Rejected')
INSERT INTO leave_status (status) VALUES ('Rejected');


-- Users
IF NOT EXISTS (SELECT 1 FROM dbo.[user] WHERE role = 'Employee')
INSERT INTO dbo.[user] (role, user_name)
VALUES ('Employee', 'John Employee');

IF NOT EXISTS (SELECT 1 FROM dbo.[user] WHERE role = 'Manager')
INSERT INTO dbo.[user] (role, user_name)
VALUES ('Manager', 'Alice Manager');

GO
