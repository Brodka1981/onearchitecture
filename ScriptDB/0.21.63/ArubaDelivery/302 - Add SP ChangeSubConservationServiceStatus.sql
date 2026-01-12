SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeSubConservationServiceStatus')
	DROP PROCEDURE [dbo].[ChangeSubConservationServiceStatus]
GO

CREATE PROCEDURE [dbo].[ChangeSubConservationServiceStatus]
	@ServiceId INT,	
	@ActivationStatusID INT,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON

	IF NOT EXISTS(SELECT * FROM [Services] WHERE [ServiceID] = @ServiceID) BEGIN
		SET @errorDesc = 'Service does not exist.'
		SET @returnValue = -1
		RETURN
	END

	IF NOT EXISTS(SELECT * FROM [SubConservationServices] WHERE [ServiceId] = @ServiceId) BEGIN
		SET @errorDesc = 'Sub Conservation Service does not exist.'
		SET @returnValue = -2
		RETURN
	END

	UPDATE [Services]
	   SET [ServiceStatusID] = @ActivationStatusID
	 WHERE [ServiceID] = @ServiceID
	   AND [ServiceStatusID] <> @ActivationStatusID

	SET @errorDesc = ''
	SET @returnValue = 1

END
GO

COMMIT TRAN
