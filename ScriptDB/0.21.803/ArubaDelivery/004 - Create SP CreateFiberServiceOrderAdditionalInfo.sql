USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceOrderAdditionalInfo')
    DROP PROCEDURE [dbo].[CreateFiberServiceOrderAdditionalInfo]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceOrderAdditionalInfo]
(
	@OrderId INT,
	@CreatedOnUtc DATETIME,
	@IsPaid BIT,
	@PaidOnUtc DATETIME,
	@OrderAdditionalInfoId INT OUTPUT
)
AS
BEGIN

	INSERT INTO FiberServiceOrderAdditionalInfo (
		OrderId,
		CreatedOnUtc,
		IsPaid,
		PaidOnUtc
	)
	VALUES (
		@OrderId,
		@CreatedOnUtc,
		@IsPaid,
		@PaidOnUtc
	)

	SELECT @OrderAdditionalInfoId = SCOPE_IDENTITY();

END