USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceFlaggedCustomerFlags')
BEGIN

    CREATE TABLE FiberServiceFlaggedCustomerFlags
    (
        FlagId INT NOT NULL,
        Code VARCHAR(255) NOT NULL,
        [Description] NVARCHAR(255) NOT NULL
    CONSTRAINT PK_FiberServiceFlaggedCustomerFlags PRIMARY KEY CLUSTERED (FlagId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceFlaggedCustomerFlags') AND [name] = 'IX_FiberServiceFlaggedCustomerFlags_Code')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceFlaggedCustomerFlags_Code ON FiberServiceFlaggedCustomerFlags(Code)
END