USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[CreateFiberServiceVoice]    Script Date: 01/04/2022 16:54:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateFiberServiceVoice')
    DROP PROCEDURE [dbo].[CreateFiberServiceVoice]
GO


CREATE PROCEDURE [dbo].[CreateFiberServiceVoice]
(
	@FiberServiceId INT,
	@ServiceStatusId INT,
	@CreatedOnUtc DATETIME,
	@FiberServiceVoiceActivationTypeId INT,
	@PhoneNumber VARCHAR(20),
	@AdditionalServiceId INT OUTPUT,
	@RequestedFrom INT
)
AS
BEGIN

	DECLARE @AdditionalServiceTypeId INT = (SELECT FiberServiceAdditionalServiceTypeId FROM FiberServiceAdditionalServiceTypes WHERE ProductCode = 'FIBER_ADDON_VOICE')

	INSERT INTO FiberServiceAdditionalServices (
		FiberServiceId,
		AdditionalServiceTypeId,
		ServiceStatusId)
	VALUES (
		@FiberServiceId, 
		@AdditionalServiceTypeId,
		@ServiceStatusId
	)

	SELECT @AdditionalServiceId = SCOPE_IDENTITY();

	INSERT INTO FiberServiceVoices (
		FiberServiceAdditionalServiceId,
		CreatedOnUtc,
		FiberServiceVoiceActivationTypeId,
		PhoneNumber,
		RequestedFrom
	)
	VALUES (
		@AdditionalServiceId,
		@CreatedOnUtc,
		@FiberServiceVoiceActivationTypeId,
		@PhoneNumber,
		@RequestedFrom		
	)

END