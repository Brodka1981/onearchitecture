SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_SPID_PostDeliveredSpidOtpService')
	DROP PROCEDURE [dbo].[USP_SPID_PostDeliveredSpidOtpService]
GO

CREATE PROCEDURE [dbo].[USP_SPID_PostDeliveredSpidOtpService]
	@ServiceID INT,
	@DurationInMonth INT,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM [Services] WHERE [ServiceID] = @ServiceID) BEGIN
		SET @errorDesc = 'Service does not exist.'
		SET @returnValue = -1
		RETURN
	END

	IF NOT EXISTS(SELECT * FROM [SpidOTPServices] WHERE [ServiceId] = @ServiceId) BEGIN
		SET @errorDesc = 'Spid Identity Service does not exist.'
		SET @returnValue = -2
		RETURN
	END


	DECLARE @CurrStatusID INT, @CurrStatusName NVARCHAR(50)
		SELECT @CurrStatusID = srv.[ServiceStatusID],
			   @CurrStatusName = s.[Name]
		  FROM [Services] srv
	INNER JOIN [ServiceStatuses] s ON s.[ServiceStatusID] = srv.[ServiceStatusID] 
		 WHERE srv.[ServiceID] = @ServiceID
	

	IF (@CurrStatusID != 8 /* ToBeActivated */)
	BEGIN
		SET @errorDesc = 'Service must be in status "ToBeActivated". Current status is "' + @CurrStatusName + '".'
		SET @returnValue = -3
		RETURN
	END


	BEGIN TRANSACTION

	BEGIN TRY
			
		DECLARE @ActivationOnUtc DATETIME = GETUTCDATE();
		DECLARE @ExpiresOnUtc DATETIME = DATEADD(MONTH, @DurationInMonth, @ActivationOnUtc);


		UPDATE [dbo].[Services] 
		SET 
			ExpiresOnUtc = @ExpiresOnUtc,
			ActivatedOnUtc = @ActivationOnUtc,
			ServiceStatusID = 2 /* Active */,
			ServiceDeliveryMessage = NULL,
			ServiceDeliveryStatusID = 1 /* Success */,
			ServiceDeliveryOnUtc = @ActivationOnUtc
		WHERE ServiceID = @ServiceID

		DECLARE  @parentServiceId INT 

		SELECT   @parentServiceId = ParentServiceID 
			FROM   [Services] 
			WHERE   [ServiceID] = @ServiceID

		IF(@parentServiceId IS NOT NULL)
		BEGIN
			UPDATE [Services]
				SET [ExpiresOnUtc] = @ExpiresOnUtc
				WHERE [ServiceID] = @parentServiceId
				AND [ExpiresOnUtc] < @ExpiresOnUtc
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
GO
