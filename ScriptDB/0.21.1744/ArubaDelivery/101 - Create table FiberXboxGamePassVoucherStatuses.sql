USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberXboxGamePassVoucherStatuses')
BEGIN

    CREATE TABLE FiberXboxGamePassVoucherStatuses
    (
        VoucherStatusId INT NOT NULL,
        [Name] NVARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberXboxGamePassVoucherStatuses PRIMARY KEY CLUSTERED (VoucherStatusId ASC)
    )

END