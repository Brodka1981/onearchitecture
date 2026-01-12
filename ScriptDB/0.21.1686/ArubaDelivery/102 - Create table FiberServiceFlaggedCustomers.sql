USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceFlaggedCustomers')
BEGIN

    CREATE TABLE FiberServiceFlaggedCustomers
    (
        FlaggedCustomerId INT IDENTITY(1,1) NOT NULL,
        FlagId INT NOT NULL,
        Reason NVARCHAR(255) NULL,
        ActiveToUtc DATETIME NULL,
        CustomerId INT NULL,
        VatNumber NVARCHAR(50) NULL
    CONSTRAINT PK_FiberServiceFlaggedCustomers PRIMARY KEY CLUSTERED (FlaggedCustomerId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceFlaggedCustomers') AND [name] = 'FK_FiberServiceFlaggedCustomers_FiberServiceFlaggedCustomerFlags')
BEGIN
    ALTER TABLE FiberServiceFlaggedCustomers WITH CHECK ADD CONSTRAINT FK_FiberServiceFlaggedCustomers_FiberServiceFlaggedCustomerFlags FOREIGN KEY(FlagId)
    REFERENCES FiberServiceFlaggedCustomerFlags (FlagId)

    ALTER TABLE FiberServiceFlaggedCustomers CHECK CONSTRAINT FK_FiberServiceFlaggedCustomers_FiberServiceFlaggedCustomerFlags
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceFlaggedCustomers') AND [name] = 'IX_FiberServiceFlaggedCustomers_OnceForCustomerId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceFlaggedCustomers_OnceForCustomerId ON FiberServiceFlaggedCustomers(FlagId, CustomerId) WHERE CustomerId IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceFlaggedCustomers') AND [name] = 'IX_FiberServiceFlaggedCustomers_OnceForVatNumber')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceFlaggedCustomers_OnceForVatNumber ON FiberServiceFlaggedCustomers(FlagId, VatNumber) WHERE VatNumber IS NOT NULL; 
END