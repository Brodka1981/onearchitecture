USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceAdditionalDeliveryResult')
    DROP PROCEDURE [dbo].[UpdateFiberServiceAdditionalDeliveryResult]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceAdditionalDeliveryResult]
(
	@ResultId INT,
	@StatusId INT,
	@ReasonCode VARCHAR(3),
	@ReasonMessage NVARCHAR(255)
)
AS
BEGIN

	UPDATE FiberServiceAdditionalDeliveryResults
	SET FiberServiceAdditionalDeliveryStatusId = @StatusId,
		ResultReasonCode = @ReasonCode,
		ResultReasonMessage = @ReasonMessage
	WHERE FiberServiceAdditionalDeliveryResultId = @ResultId

END