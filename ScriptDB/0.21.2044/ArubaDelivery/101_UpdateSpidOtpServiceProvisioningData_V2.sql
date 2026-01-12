USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' and name = 'UpdateSpidOtpServiceProvisioningData_V2')
	DROP PROCEDURE [dbo].[UpdateSpidOtpServiceProvisioningData_V2]
GO


CREATE PROCEDURE [dbo].[UpdateSpidOtpServiceProvisioningData_V2]
(
    @ServiceId INT,	
	@DeviceId INT,
	@ActivationStatusID INT,
	@ActivatedOnUtc DATETIME = NULL,
	@ExpirationDate DATETIME = NULL,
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
			 DECLARE @OTPType INT
			
			SELECT  @OTPType = OTPServiceTypeId 
			   FROM  [SpidOTPServices] 
			  WHERE  [ServiceId] = @ServiceId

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
            
			IF @ExpirationDate IS NULL BEGIN
				-- Recupero della data di scadenza dell'identità
				DECLARE @ParentServiceExpirationDate DATETIME
				SELECT @ParentServiceExpirationDate = ExpiresOnUtc
				FROM [Services]
				WHERE [ServiceID] = @parentServiceId
				AND [ParentServiceID] IS NULL

				DECLARE @CalculatedExpirationDate DATETIME
				SET @CalculatedExpirationDate = @ExpiresOnUtc
				DECLARE @MonthDifference INT
				SET @MonthDifference = DATEDIFF(MONTH, @ParentServiceExpirationDate, @CalculatedExpirationDate)

				IF @CalculatedExpirationDate > @ParentServiceExpirationDate BEGIN
					-- la credenziale non deve scadere dopo l'identità
					SET @CalculatedExpirationDate = @ParentServiceExpirationDate
				END
				ELSE IF @CalculatedExpirationDate < @ParentServiceExpirationDate BEGIN
					-- Se MonthDifference è zero, allora le date sono nello stesso mese e anno, quindi si allinea anche il giorno
					IF @MonthDifference = 0 BEGIN
						SET @CalculatedExpirationDate = @ParentServiceExpirationDate
					END
				END
			END
			ELSE BEGIN
				SET @CalculatedExpirationDate = @ExpirationDate
			END

			UPDATE   [Services]
			   SET   [ActivatedOnUtc] = @ActivatedOnUtc
				   , [ExpiresOnUtc] = @CalculatedExpirationDate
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
