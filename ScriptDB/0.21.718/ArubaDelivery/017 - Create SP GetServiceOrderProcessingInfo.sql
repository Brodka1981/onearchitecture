USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetServiceOrderProcessingInfo')
    DROP PROCEDURE [dbo].[GetServiceOrderProcessingInfo]
GO

CREATE PROCEDURE [dbo].[GetServiceOrderProcessingInfo]
(
	@ServiceId INT,
	@OrderId INT
)
AS
BEGIN

    SELECT
		InProcessing,
		Processed
	FROM ServiceOrdersToProcess
	WHERE ServiceId = @ServiceId AND OrderId = @OrderId

END