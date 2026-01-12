USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceActivationBillingType')
    DROP PROCEDURE [dbo].[SetFiberServiceActivationBillingType]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceActivationBillingType]
(
    @ServiceId INT,
    @ActivationBillingTypeId INT
)
AS
BEGIN

    UPDATE FiberServices
    SET ActivationBillingTypeId = @ActivationBillingTypeId
    WHERE ServiceId = @ServiceId

END