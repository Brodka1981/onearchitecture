USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAutoDeactivationRequest')
    DROP PROCEDURE [dbo].[SetFiberServiceAutoDeactivationRequest]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAutoDeactivationRequest]
(
    @ServiceId INT,
	@AutoDeactivationRequest BIT	
)
AS
BEGIN

    UPDATE FiberServices
	SET AutoDeactivationRequested = @AutoDeactivationRequest		
	WHERE ServiceId = @ServiceId

END