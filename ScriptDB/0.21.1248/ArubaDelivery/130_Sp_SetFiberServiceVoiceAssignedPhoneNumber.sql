USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceAssignedPhoneNumber')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceAssignedPhoneNumber
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceAssignedPhoneNumber
	@ServiceId INT,
	@AssignedPhoneNumber VARCHAR(20)
AS
BEGIN

    SET NOCOUNT ON;

	UPDATE fsv
		SET AssignedPhoneNumber = @AssignedPhoneNumber
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE ServiceId = @ServiceId

END
GO
