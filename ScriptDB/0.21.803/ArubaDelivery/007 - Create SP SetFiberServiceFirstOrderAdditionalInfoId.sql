USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceFirstOrderAdditionalInfoId')
    DROP PROCEDURE [dbo].[SetFiberServiceFirstOrderAdditionalInfoId]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceFirstOrderAdditionalInfoId]
(
	@ServiceId INT,
	@FirstOrderAdditionalInfoId INT
)
AS
BEGIN

	UPDATE FiberServices
	SET FirstOrderAdditionalInfoId = @FirstOrderAdditionalInfoId
	WHERE ServiceId = @ServiceId

END