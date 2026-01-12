USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceRadiusUserId')
	DROP PROCEDURE [dbo].[SetFiberServiceRadiusUserId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceRadiusUserId]
(	
	@ServiceId INT,
	@UserId INT
)
AS
BEGIN
    
    UPDATE FiberServices
    SET RadiusUserId = @UserId
    WHERE ServiceId = @ServiceId

END