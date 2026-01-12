USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceDeactivationReasons')
BEGIN

    CREATE TABLE FiberServiceDeactivationReasons
    (
        FiberServiceDeactivationReasonId INT NOT NULL,
        [Name] NVARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberServiceDeactivationReasons PRIMARY KEY CLUSTERED (FiberServiceDeactivationReasonId ASC)
    )

END