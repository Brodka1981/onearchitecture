USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceReferralCodes')
BEGIN

    CREATE TABLE FiberServiceReferralCodes
    (
        ReferralCode CHAR(5),
        [Order] INT NOT NULL,
        FiberServiceId INT NULL
    CONSTRAINT PK_FiberServiceReferralCodes PRIMARY KEY CLUSTERED (ReferralCode ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceReferralCodes') AND [name] = 'FK_FiberServiceReferralCodes_FiberServices')
BEGIN
    ALTER TABLE FiberServiceReferralCodes WITH CHECK ADD CONSTRAINT FK_FiberServiceReferralCodes_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices (ServiceId)

    ALTER TABLE FiberServiceReferralCodes CHECK CONSTRAINT FK_FiberServiceReferralCodes_FiberServices
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceReferralCodes') AND [name] = 'IX_FiberServiceReferralCodes_OneForFiberServiceId')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceReferralCodes_OneForFiberServiceId ON FiberServiceReferralCodes(FiberServiceId) WHERE FiberServiceId IS NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberServiceReferralCodes') AND [name] = 'IX_FiberServiceReferralCodes_Seek')
BEGIN
    CREATE NONCLUSTERED INDEX IX_FiberServiceReferralCodes_Seek ON FiberServiceReferralCodes(FiberServiceId ASC, [Order] ASC)
END

