SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateSubConservationServiceDetails')
	DROP PROCEDURE [dbo].[UpdateSubConservationServiceDetails]
GO

CREATE PROCEDURE [dbo].[UpdateSubConservationServiceDetails]
	@ServiceId INT,	
	@NrClasses INT,
	@GbStorage INT,
	@ExpireOnUtc DATETIME,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON
	BEGIN TRY
		SET @ExpireOnUtc = CONVERT(DATE, @ExpireOnUtc)
	END TRY
	BEGIN CATCH
	SET @errorDesc = 'Expire date is not a valid date.'
		SET @returnValue = -1
		RETURN
	END CATCH


	IF NOT EXISTS(SELECT * FROM [Services] WHERE [ServiceID] = @ServiceID) BEGIN
		SET @errorDesc = 'Service does not exist.'
		SET @returnValue = -1
		RETURN
	END

	IF NOT EXISTS(SELECT * FROM [SubConservationServices] WHERE [ServiceId] = @ServiceId) BEGIN
		SET @errorDesc = 'SubConservation Service does not exist.'
		SET @returnValue = -2
		RETURN
	END
	
	IF (@NrClasses IS NULL OR @NrClasses = 0) BEGIN
		SET @errorDesc = 'Nr of classes not set.'
		SET @returnValue = -1
		RETURN
	END

	IF (@GbStorage IS NULL OR @GbStorage = 0) BEGIN
		SET @errorDesc = 'Storage Gb not set.'
		SET @returnValue = -1
		RETURN
	END	

	BEGIN TRANSACTION
		BEGIN TRY

		UPDATE   [SubConservationServices]
		   SET   [NClasses] = @NrClasses
		       , [NGBStorage] = @GbStorage
		 WHERE   [ServiceId] = @ServiceId


		 if @ExpireOnUtc IS NOT NULL
		 BEGIN
		   UPDATE [Services]
		   SET    [ExpiresOnUtc] = @ExpireOnUtc			  
		   WHERE  [ServiceID] = @ServiceID
		 END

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