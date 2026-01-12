USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOFServiceId')
	DROP PROCEDURE [dbo].[SetFiberServiceOFServiceId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOFServiceId]
(
	@ServiceId INT,
	@OFServiceId VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServices
    SET OFServiceId = @OFServiceId
	WHERE ServiceId = @ServiceId

END