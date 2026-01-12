USE [ArubaDelivery]
GO

SET XACT_ABORT ON
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

BEGIN TRANSACTION

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Office365AuthorizationLinks')
BEGIN
    CREATE TABLE Office365AuthorizationLinks (
        AuthorizationLinksGuid UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        CreationDate DATE NOT NULL,
        ExpirationDate DATE NOT NULL,
        ServiceID INT NOT NULL,
        IsValid BIT NOT NULL DEFAULT 1, -- TRUE come default
        IsUsed BIT NOT NULL DEFAULT 0, -- FALSE come default
        UsedDate DATE NULL
    )
END
GO

COMMIT
GO
