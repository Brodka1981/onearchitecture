USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceCgnatEnabled')
	DROP PROCEDURE [dbo].[SetFiberServiceCgnatEnabled]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceCgnatEnabled]
(
	@ServiceId INT,
	@IsCgnatEnabled BIT
)
AS
BEGIN

	UPDATE FiberServices
	SET IsCgnatEnabled = @IsCgnatEnabled
	WHERE ServiceId = @ServiceId

END