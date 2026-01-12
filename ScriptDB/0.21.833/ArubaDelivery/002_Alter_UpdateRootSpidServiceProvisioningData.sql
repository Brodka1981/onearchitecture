USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF (
    EXISTS( SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name ='UpdateRootSpidServiceProvisioningData')
    OR
    EXISTS( SELECT TOP 1 1 FROM sys.procedures WHERE name ='UpdateRootSpidServiceProvisioningData')
)
BEGIN 
    DROP PROCEDURE [dbo].[UpdateRootSpidServiceProvisioningData]
END    
GO


CREATE PROCEDURE [dbo].[UpdateRootSpidServiceProvisioningData]
	@ServiceId INT,	
	@IdentityId VARCHAR(100),
	@EncryptedIdentityId VARCHAR(200),
	@ActivationStatusID INT,
	@ActivatedOnUtc DATETIME = NULL,
	@DefaultDurationInYears INT = 2,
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

	IF NOT EXISTS(SELECT * FROM [SpidIdentityServices] WHERE [ServiceId] = @ServiceId) BEGIN
		SET @errorDesc = 'Spid Identity Service does not exist.'
		SET @returnValue = -2
		RETURN
	END

	BEGIN TRANSACTION
		BEGIN TRY

		IF @ActivatedOnUtc IS NULL SET @ActivatedOnUtc = GETUTCDATE()
	
        -- Save actual in history
        EXEC USP_InsertServicesHistory @ServiceId, 'UpdateRootSpidServiceProvisioningData'

		UPDATE   [SpidIdentityServices]
		   SET   [IdentityId] = @IdentityId
		       , [EncryptedIdentityId] = @EncryptedIdentityId
		 WHERE   [ServiceId] = @ServiceId

		 DECLARE @Duration INT

		 SELECT  @Duration = Duration 
		   FROM  [SpidOTPServices] 
		  WHERE  [ServiceId] = @ServiceId

			SET  @Duration = ISNULL(@Duration, ISNULL(@DefaultDurationInYears, 2))
		DECLARE  @ExpiresOnUtc DATETIME = DATEADD(YEAR, @Duration, @ActivatedOnUtc)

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
