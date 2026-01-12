USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceAdditionalDeliveryResult')
    DROP PROCEDURE [dbo].[CreateFiberServiceAdditionalDeliveryResult]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceAdditionalDeliveryResult]
(
	@StatusId INT,
	@ReasonCode VARCHAR(3),
	@ReasonMessage NVARCHAR(255),
	@ResultId INT OUTPUT
)
AS
BEGIN

	INSERT INTO FiberServiceAdditionalDeliveryResults (
		FiberServiceAdditionalDeliveryStatusId,
		ResultReasonCode,
		ResultReasonMessage
	)
	VALUES (
		@StatusId,
		@ReasonCode,
		@ReasonMessage
	)

	SELECT @ResultId = SCOPE_IDENTITY();

END