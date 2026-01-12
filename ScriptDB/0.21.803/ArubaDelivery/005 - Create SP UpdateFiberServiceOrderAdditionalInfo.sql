USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceOrderAdditionalInfo')
    DROP PROCEDURE [dbo].[UpdateFiberServiceOrderAdditionalInfo]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceOrderAdditionalInfo]
(
	@OrderAdditionalInfoId INT,
	@OrderId INT,
	@CreatedOnUtc DATETIME,
	@IsPaid BIT,
	@PaidOnUtc DATETIME
)
AS
BEGIN

	UPDATE FiberServiceOrderAdditionalInfo
	SET OrderId = @OrderId,
		CreatedOnUtc = @CreatedOnUtc,
		IsPaid = @IsPaid,
		PaidOnUtc = @PaidOnUtc
	WHERE FiberServiceOrderAdditionalInfoId = @OrderAdditionalInfoId

END