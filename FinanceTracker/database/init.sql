IF DB_ID('FinanceTrackerDB') IS NOT NULL
BEGIN
    ALTER DATABASE FinanceTrackerDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FinanceTrackerDB;
END
GO
CREATE DATABASE FinanceTrackerDB;
GO
USE FinanceTrackerDB;
GO

CREATE TABLE Users (
    UserId             INT PRIMARY KEY IDENTITY(1,1),
    Username           NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash       NVARCHAR(200) NOT NULL,
    Role               NVARCHAR(20) NOT NULL DEFAULT 'User'
                       CONSTRAINT CK_Users_Role CHECK (Role IN ('SuperAdmin','Admin','User')),
    IsBlocked          BIT NOT NULL DEFAULT 0,
    Theme              NVARCHAR(10) NOT NULL DEFAULT 'Dark',
    Language           NVARCHAR(5) NOT NULL DEFAULT 'ru',
    SecurityQuestion   NVARCHAR(200) NULL,
    SecurityAnswerHash NVARCHAR(200) NULL,
    CreatedAt          DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Accounts (
    AccountId   INT PRIMARY KEY IDENTITY(1,1),
    UserId      INT NOT NULL,
    Name        NVARCHAR(100) NOT NULL,
    Balance     DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Accounts_Users FOREIGN KEY (UserId)
        REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE Categories (
    CategoryId   INT PRIMARY KEY IDENTITY(1,1),
    UserId       INT NOT NULL,
    Name         NVARCHAR(100) NOT NULL,
    Type         NVARCHAR(10) NOT NULL CHECK (Type IN ('Income','Expense')),
    CONSTRAINT FK_Categories_Users FOREIGN KEY (UserId)
        REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY IDENTITY(1,1),
    UserId        INT NOT NULL,
    AccountId     INT NOT NULL,
    CategoryId    INT NOT NULL,
    Amount        DECIMAL(12,2) NOT NULL CHECK (Amount > 0),
    Date          DATE NOT NULL DEFAULT GETDATE(),
    Description   NVARCHAR(200) NULL,
    CONSTRAINT FK_Transactions_Users FOREIGN KEY (UserId)
        REFERENCES Users(UserId) ON DELETE CASCADE,
    CONSTRAINT FK_Transactions_Accounts FOREIGN KEY (AccountId)
        REFERENCES Accounts(AccountId),
    CONSTRAINT FK_Transactions_Categories FOREIGN KEY (CategoryId)
        REFERENCES Categories(CategoryId)
);

CREATE TABLE Budgets (
    BudgetId     INT PRIMARY KEY IDENTITY(1,1),
    UserId       INT NOT NULL,
    CategoryId   INT NOT NULL,
    MonthlyLimit DECIMAL(12,2) NOT NULL,
    Month        INT NOT NULL,
    Year         INT NOT NULL,
    CONSTRAINT FK_Budgets_Users FOREIGN KEY (UserId)
        REFERENCES Users(UserId) ON DELETE CASCADE,
    CONSTRAINT FK_Budgets_Categories FOREIGN KEY (CategoryId)
        REFERENCES Categories(CategoryId),
    CONSTRAINT UQ_Budgets UNIQUE (UserId, CategoryId, Month, Year)
);

CREATE INDEX IX_Transactions_User ON Transactions(UserId);
CREATE INDEX IX_Accounts_User ON Accounts(UserId);
GO

INSERT INTO Users (Username, PasswordHash, Role, Theme, Language, SecurityQuestion, SecurityAnswerHash)
VALUES (
    N'shizaaa',
    N'A665A45920422F9D417E4867EFDC4FB8A04A1F3FFF1FA07E998E86F7F7A27AE3',
    'SuperAdmin',
    'Dark',
    'ru',
    N'Кличка первого питомца?',
    N'5F4DCC3B5AA765D61D8327DEB882CF99A5225E6C3F9C2F5C1E0C2A3D4E5F6A7B'
);
GO
