USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOperationRequestNotificationId')
    DROP PROCEDURE [dbo].[SetFiberServiceOperationRequestNotificationId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOperationRequestNotificationId]
(	
	@OperationId INT,
	@RequestNotificationId NVARCHAR(100)
)
AS
BEGIN

	UPDATE FiberServiceOperations
	SET RequestNotificationId = @RequestNotificationId
	WHERE FiberServiceOperationId = @OperationId

END