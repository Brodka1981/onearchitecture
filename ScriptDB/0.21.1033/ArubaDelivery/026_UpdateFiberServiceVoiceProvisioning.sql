USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateFiberServiceVoiceProvisioning')
    DROP PROCEDURE [dbo].[UpdateFiberServiceVoiceProvisioning]
GO

CREATE PROCEDURE [dbo].[UpdateFiberServiceVoiceProvisioning]
	@FiberServiceAdditionalServiceId INT,
	@PhoneNumber VARCHAR(20),
	@ServiceStatusId INT,
	@MessageNetUserId VARCHAR(20),
	@MessageNetUri VARCHAR(20),
	@MigrationCode VARCHAR(50),
	@FiberServiceVoiceActivationTypeId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	UPDATE [dbo].[FiberServiceVoices] SET PhoneNumber = @PhoneNumber, MessageNetUserId = @MessageNetUserId, MessageNetUri = @MessageNetUri, MigrationCode = @MigrationCode, FiberServiceVoiceActivationTypeId = @FiberServiceVoiceActivationTypeId  WHERE FiberServiceAdditionalServiceId = @FiberServiceAdditionalServiceId;
	IF(@ServiceStatusId <> 2)
		UPDATE [dbo].[FiberServiceAdditionalServices] SET ServiceStatusId = @ServiceStatusId  WHERE FiberServiceAdditionalServiceId = @FiberServiceAdditionalServiceId;

END
GO
