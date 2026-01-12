SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'UpdateRootSpidServiceIdentityId')
	DROP PROCEDURE [dbo].[UpdateRootSpidServiceIdentityId]
GO

CREATE PROCEDURE [dbo].[UpdateRootSpidServiceIdentityId]
	@ServiceId INT,	
	@IdentityId VARCHAR(100),
	@EncryptedIdentityId VARCHAR(200),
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

		UPDATE   [SpidIdentityServices]
		   SET   [IdentityId] = @IdentityId
		       , [EncryptedIdentityId] = @EncryptedIdentityId
		 WHERE   [ServiceId] = @ServiceId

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