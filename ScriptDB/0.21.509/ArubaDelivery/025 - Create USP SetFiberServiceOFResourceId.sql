USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOFResourceId')
	DROP PROCEDURE [dbo].[SetFiberServiceOFResourceId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOFResourceId]
(
	@ServiceId INT,
	@OFResourceId VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServices
    SET OFResourceId = @OFResourceId
	WHERE ServiceId = @ServiceId

END