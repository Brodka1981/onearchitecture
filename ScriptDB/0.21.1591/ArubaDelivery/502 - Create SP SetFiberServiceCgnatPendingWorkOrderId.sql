USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCgnatPendingWorkOrderId')
	DROP PROCEDURE [dbo].[SetFiberServiceCgnatPendingWorkOrderId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCgnatPendingWorkOrderId]
(
	@ServiceId INT,
	@CgnatPendingWorkOrderId INT
)
AS
BEGIN

	UPDATE FiberServices
	SET CgnatPendingWorkOrderId = @CgnatPendingWorkOrderId
	WHERE ServiceId = @ServiceId

END