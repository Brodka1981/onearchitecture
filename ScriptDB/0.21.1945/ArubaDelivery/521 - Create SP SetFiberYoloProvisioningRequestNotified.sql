USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberYoloProvisioningRequestNotified')
    DROP PROCEDURE [dbo].[SetFiberYoloProvisioningRequestNotified]
GO

CREATE PROCEDURE [dbo].[SetFiberYoloProvisioningRequestNotified]
(
    @RequestId INT,
    @NotifiedOnUtc DATETIME
)
AS
BEGIN

    UPDATE FiberYoloProvisioningRequests
    SET ResultNotifiedOnUtc = @NotifiedOnUtc
    WHERE RequestId = @RequestId

END