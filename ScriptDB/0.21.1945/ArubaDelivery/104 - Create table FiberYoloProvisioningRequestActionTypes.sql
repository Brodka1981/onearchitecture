USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberYoloProvisioningRequestActionTypes')
BEGIN

    CREATE TABLE FiberYoloProvisioningRequestActionTypes
    (
        ActionTypeId INT NOT NULL,
        Code VARCHAR(2) NOT NULL,
        [Description] NVARCHAR(50) NOT NULL
    CONSTRAINT PK_FiberYoloProvisioningRequestActionTypes PRIMARY KEY CLUSTERED (ActionTypeId ASC)
    )

END