USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFWe2eId')
    DROP PROCEDURE [dbo].[SetFiberServiceFWe2eId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFWe2eId]
(
	@ServiceId INT,
	@FWe2eId VARCHAR(50)
)
AS
BEGIN

	UPDATE FiberServices
	SET FWe2eId = @FWe2eId
	WHERE ServiceId = @ServiceId

END