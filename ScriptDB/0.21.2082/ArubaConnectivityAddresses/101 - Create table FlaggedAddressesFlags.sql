USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FlaggedAddressesFlags')
BEGIN

    CREATE TABLE FlaggedAddressesFlags
    (
        FlagId INT NOT NULL,
        Code VARCHAR(255) NOT NULL,
        [Description] NVARCHAR(255) NOT NULL
    CONSTRAINT PK_FlaggedAddressesFlags PRIMARY KEY CLUSTERED (FlagId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FlaggedAddressesFlags') AND [name] = 'IX_FlaggedAddressesFlags_Code')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FlaggedAddressesFlags_Code ON FlaggedAddressesFlags(Code)
END