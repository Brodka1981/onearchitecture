USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

ALTER PROCEDURE [dbo].[CreateFiberServiceVoice]
(
	@FiberServiceId INT,
	@ServiceStatusId INT,
	@CreatedOnUtc DATETIME,
	@FiberServiceVoiceActivationTypeId INT,
	@PhoneNumber VARCHAR(20),
	@MigrationCode VARCHAR(50),
	@AdditionalServiceId INT OUTPUT,
	@RequestedFrom INT,
	@FiberServiceVoiceProfileId INT = 1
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
		MigrationCode,
		RequestedFrom,
		FiberServiceVoiceProfileId
	)
	VALUES (
		@AdditionalServiceId,
		@CreatedOnUtc,
		@FiberServiceVoiceActivationTypeId,
		@PhoneNumber,
		@MigrationCode,
		@RequestedFrom,
		@FiberServiceVoiceProfileId
	)

END
GO
