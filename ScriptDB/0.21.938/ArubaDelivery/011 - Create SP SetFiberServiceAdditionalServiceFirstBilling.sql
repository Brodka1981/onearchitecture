USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceFirstBilling')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceFirstBilling]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceFirstBilling]
(
    @AdditionalServiceId INT,
	@FirstBilledOnUtc DATETIME,
	@BillingAdjustmentOrderItemId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
	SET FirstBilledOnUtc = @FirstBilledOnUtc,
		BillingAdjustmentOrderItemId = @BillingAdjustmentOrderItemId
	WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END
