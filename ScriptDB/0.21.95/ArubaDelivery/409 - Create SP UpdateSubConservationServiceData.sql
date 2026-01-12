SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateSubConservationServiceData')
	DROP PROCEDURE [dbo].[UpdateSubConservationServiceData]
GO

CREATE PROCEDURE [dbo].[UpdateSubConservationServiceData]
	@ServiceId INT,	
	@UserName VARCHAR(150),
	@ActivatedOnUtc DATETIME,
	@ExpiresOnUtc DATETIME,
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

	BEGIN TRANSACTION
		BEGIN TRY

			UPDATE   [SubConservationServices]
			   SET   [UserName] = @UserName
			 WHERE   [ServiceId] = @ServiceId

			UPDATE   [Services]
			   SET   [ActivatedOnUtc] = @ActivatedOnUtc
				   , [ExpiresOnUtc] = @ExpiresOnUtc
				   , [ServiceStatusID] = @ActivationStatusID
			 WHERE   [ServiceID] = @ServiceID

		SET @errorDesc = ''
		SET @returnValue = 1

		COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO

COMMIT TRAN
