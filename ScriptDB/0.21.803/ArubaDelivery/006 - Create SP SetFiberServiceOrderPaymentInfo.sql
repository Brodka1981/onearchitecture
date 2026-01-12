USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOrderPaymentInfo')
    DROP PROCEDURE [dbo].[SetFiberServiceOrderPaymentInfo]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOrderPaymentInfo]
(
	@OrderAdditionalInfoId INT,
	@IsPaid BIT,
	@PaidOnUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServiceOrderAdditionalInfo
	SET IsPaid = @IsPaid,
		PaidOnUtc = @PaidOnUtc
	WHERE FiberServiceOrderAdditionalInfoId = @OrderAdditionalInfoId

END