USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceAdditionalService')
    DROP PROCEDURE [dbo].[CreateFiberServiceAdditionalService]
GO

CREATE PROCEDURE [dbo].[CreateFiberServiceAdditionalService]
(
    @FiberServiceId INT,
	@AdditionalServiceTypeId INT,
	@ServiceStatusId INT,
	@AdditionalServiceId INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberServiceAdditionalServices(FiberServiceId, AdditionalServiceTypeId, ServiceStatusId)
	VALUES (@FiberServiceId, @AdditionalServiceTypeId, @ServiceStatusId)

	SELECT @AdditionalServiceId = SCOPE_IDENTITY();

END
