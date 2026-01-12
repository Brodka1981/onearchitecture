USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceBillingRate')
    DROP PROCEDURE [dbo].[SetFiberServiceBillingRate]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceBillingRate]
(
    @ServiceId INT,
    @RateId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET BillingRateId = @RateId
    WHERE ServiceId = @ServiceId

END
