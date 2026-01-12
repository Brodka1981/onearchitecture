USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FlaggedAddresses')
BEGIN

    CREATE TABLE FlaggedAddresses
    (
        FlaggedAddressId INT IDENTITY(1,1) NOT NULL,
        FlagId INT NOT NULL,
        Reason NVARCHAR(255) NULL,
        EgonStreetId BIGINT NULL,
        EgonAddressId BIGINT NULL
    CONSTRAINT PK_FlaggedAddresses PRIMARY KEY CLUSTERED (FlaggedAddressId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FlaggedAddresses') AND [name] = 'FK_FlaggedAddresses_FlaggedAddressesFlags')
BEGIN
    ALTER TABLE FlaggedAddresses WITH CHECK ADD CONSTRAINT FK_FlaggedAddresses_FlaggedAddressesFlags FOREIGN KEY(FlagId)
    REFERENCES FlaggedAddressesFlags (FlagId)

    ALTER TABLE FlaggedAddresses CHECK CONSTRAINT FK_FlaggedAddresses_FlaggedAddressesFlags
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FlaggedAddresses') AND [name] = 'IX_FlaggedAddresses_OnceForEgonStreetId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FlaggedAddresses_OnceForEgonStreetId ON FlaggedAddresses(FlagId, EgonStreetId) WHERE EgonStreetId IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FlaggedAddresses') AND [name] = 'IX_FlaggedAddresses_OnceForEgonAddressId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FlaggedAddresses_OnceForEgonAddressId ON FlaggedAddresses(FlagId, EgonAddressId) WHERE EgonAddressId IS NOT NULL; 
END