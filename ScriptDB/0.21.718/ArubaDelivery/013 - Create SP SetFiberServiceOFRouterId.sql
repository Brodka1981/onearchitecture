USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceOFRouterId')
    DROP PROCEDURE [dbo].[SetFiberServiceOFRouterId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceOFRouterId]
(
    @ServiceId INT,
	@OFRouterId VARCHAR(50)
)
AS
BEGIN

    UPDATE FiberServices
	SET OFRouterId = @OFRouterId
	WHERE ServiceId = @ServiceId

END