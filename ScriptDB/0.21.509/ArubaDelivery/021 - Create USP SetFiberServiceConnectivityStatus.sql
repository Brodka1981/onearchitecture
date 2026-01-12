USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceConnectivityStatus')
	DROP PROCEDURE [dbo].[SetFiberServiceConnectivityStatus]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceConnectivityStatus]
(	
	@ServiceId INT,
	@ConnectivityServiceStatusId INT
)
AS
BEGIN

	UPDATE FiberServices
	SET ConnectivityServiceStatusId = @ConnectivityServiceStatusId
	WHERE ServiceId = @ServiceId

END