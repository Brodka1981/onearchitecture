USE [ArubaDelivery]
GO

SET XACT_ABORT ON
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

BEGIN TRANSACTION

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Office365InternalCerberoTenants')
BEGIN
    CREATE TABLE Office365InternalCerberoTenants (
        PartnerCenterCustomerId NVARCHAR(100) NOT NULL PRIMARY KEY,
        InternalCerberoTenantID INT IDENTITY(1,1) NOT NULL
    )

    CREATE UNIQUE INDEX UX_InternalCerberoTenantID ON Office365InternalCerberoTenants (InternalCerberoTenantID)
END
GO

COMMIT
GO
