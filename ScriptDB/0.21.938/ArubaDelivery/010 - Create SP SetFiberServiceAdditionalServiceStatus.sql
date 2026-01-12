USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceAdditionalServiceStatus')
    DROP PROCEDURE [dbo].[SetFiberServiceAdditionalServiceStatus]
GO

CREATE PROCEDURE [dbo].[SetFiberServiceAdditionalServiceStatus]
(
    @AdditionalServiceId INT,
	@ServiceStatusId INT
)
AS
BEGIN

    UPDATE FiberServiceAdditionalServices
	SET ServiceStatusId = @ServiceStatusId
	WHERE FiberServiceAdditionalServiceId = @AdditionalServiceId

END
