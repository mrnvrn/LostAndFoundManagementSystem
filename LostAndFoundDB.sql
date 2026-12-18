IF DB_ID('LostAndFoundDB') IS NULL
    CREATE DATABASE LostAndFoundDB;
GO

USE LostAndFoundDB;
GO

IF OBJECT_ID('dbo.Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Items (
        ClaimNumber  NVARCHAR(50)  NOT NULL PRIMARY KEY,
        Description  NVARCHAR(255) NOT NULL,
        DateRecorded DATETIME      NOT NULL DEFAULT GETDATE()
    );
END
GO

IF COL_LENGTH('dbo.Items', 'ItemName') IS NULL
BEGIN
    ALTER TABLE dbo.Items ADD
        ItemName        NVARCHAR(100) NOT NULL CONSTRAINT DF_Items_ItemName DEFAULT '',
        Category        NVARCHAR(50)  NOT NULL CONSTRAINT DF_Items_Category DEFAULT 'Others',
        LocationFound   NVARCHAR(100) NOT NULL CONSTRAINT DF_Items_Location DEFAULT 'Unknown',
        DateFound       DATE          NOT NULL CONSTRAINT DF_Items_DateFound DEFAULT (CONVERT(date, GETDATE())),
        Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Items_Status DEFAULT 'Unclaimed',
        ClaimantName    NVARCHAR(100) NULL,
        ClaimantContact NVARCHAR(50)  NULL,
        DateClaimed     DATETIME      NULL,
        ReleasedBy      NVARCHAR(50)  NULL;
END
GO

UPDATE dbo.Items
SET ItemName = Description,
    DateFound = CONVERT(date, DateRecorded)
WHERE ItemName = '';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Items WHERE ClaimNumber = 'LF-001')
    INSERT INTO dbo.Items (ClaimNumber, ItemName, Category, LocationFound, Description)
    VALUES ('LF-001', 'Black Bag', 'Bag', 'Canteen', 'Black backpack with a red keychain');

IF NOT EXISTS (SELECT 1 FROM dbo.Items WHERE ClaimNumber = 'LF-002')
    INSERT INTO dbo.Items (ClaimNumber, ItemName, Category, LocationFound, Description)
    VALUES ('LF-002', 'Cellphone', 'Phone', 'Room 204', 'Blue phone case with a crack on the corner');
GO

SELECT * FROM dbo.Items;