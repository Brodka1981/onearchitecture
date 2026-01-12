USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberXboxGamePassVoucherProcessingStatuses')
BEGIN

    CREATE TABLE FiberXboxGamePassVoucherProcessingStatuses
    (
        ProcessingStatusId INT NOT NULL,
        [Name] NVARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberXboxGamePassVoucherProcessingStatuses PRIMARY KEY CLUSTERED (ProcessingStatusId ASC)
    )

END