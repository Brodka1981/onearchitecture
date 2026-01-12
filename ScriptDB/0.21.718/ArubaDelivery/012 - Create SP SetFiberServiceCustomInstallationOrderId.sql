USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCustomInstallationOrderId')
    DROP PROCEDURE [dbo].[SetFiberServiceCustomInstallationOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCustomInstallationOrderId]
(
    @ServiceId INT,
	@OrderId INT
)
AS
BEGIN

    UPDATE FiberServices
	SET CustomInstallationOrderId = @OrderId
	WHERE ServiceId = @ServiceId

END