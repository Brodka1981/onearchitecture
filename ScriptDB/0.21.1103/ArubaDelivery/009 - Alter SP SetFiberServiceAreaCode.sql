USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAreaCode')
	DROP PROCEDURE [dbo].[SetFiberServiceAreaCode]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAreaCode]
(
	@ServiceId INT,
	@AreaCode VARCHAR(50)
)
AS
BEGIN

	UPDATE FiberServices
	SET AreaCode = @AreaCode
	WHERE ServiceId = @ServiceId

END