USE [ArubaDelivery]

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF (
    EXISTS( SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name ='UpdateSpidOtpServiceProvisioningData')
    OR
    EXISTS( SELECT TOP 1 1 FROM sys.procedures WHERE name ='UpdateSpidOtpServiceProvisioningData')
)
BEGIN 
    DROP PROCEDURE [dbo].[UpdateSpidOtpServiceProvisioningData]
END    
GO

CREATE PROCEDURE [dbo].[UpdateSpidOtpServiceProvisioningData]
(
    @ServiceId INT,	
	@DeviceId INT,
	@ActivationStatusID INT,
	@ActivatedOnUtc DATETIME = NULL,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
)
AS
BEGIN

SET NOCOUNT ON
	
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

	BEGIN TRANSACTION
		BEGIN TRY

            -- Save actual in history
            EXEC USP_InsertServicesHistory @ServiceId, 'UpdateSpidOtpServiceProvisioningData'

			IF @ActivatedOnUtc IS NULL SET @ActivatedOnUtc = GETUTCDATE()
	
			UPDATE   [SpidOTPServices]
			   SET   [CredentialID] = @DeviceId
			 WHERE   [ServiceId] = @ServiceId

			 DECLARE @Duration INT

			 SELECT  @Duration = Duration 
			   FROM  [SpidOTPServices] 
			  WHERE  [ServiceId] = @ServiceId

			IF @Duration IS NULL BEGIN
				SET @errorDesc = 'Spid OTP Service Duration cannot be null.'
				SET @returnValue = -2
				ROLLBACK TRAN
				RETURN
			END

			DECLARE  @ExpiresOnUtc DATETIME = DATEADD(MONTH, @Duration, @ActivatedOnUtc)

			UPDATE   [Services]
			   SET   [ActivatedOnUtc] = @ActivatedOnUtc
				   , [ExpiresOnUtc] = @ExpiresOnUtc
				   , [ServiceStatusID] = @ActivationStatusID
			 WHERE   [ServiceID] = @ServiceID

			DECLARE  @parentServiceId INT 

			SELECT   @parentServiceId = ParentServiceID 
			  FROM   [Services] 
			 WHERE   [ServiceID] = @ServiceID

			IF @parentServiceId IS NULL BEGIN
				SET @errorDesc = 'Spid OTP Service Parent Service cannot be null.'
				SET @returnValue = -2
				ROLLBACK TRAN
				RETURN
			END

				UPDATE [Services]
				   SET [ExpiresOnUtc] = @ExpiresOnUtc
				 WHERE [ServiceID] = @parentServiceId
				   AND [ExpiresOnUtc] < @ExpiresOnUtc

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
