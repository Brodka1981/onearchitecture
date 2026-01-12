SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'UpdateSpidOtpServiceStatus') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].UpdateSpidOtpServiceStatus
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].UpdateSpidOtpServiceStatus
	@ServiceID INT,
	@ServiceStatusID INT,
	@ExpiresOnUtc datetime,
	@ServiceDeliveryMessage varchar(max) = null,
	@OnUtc datetime,
	@By varchar(128),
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

	IF NOT EXISTS(SELECT * FROM [SpidOTPServices] WHERE [ServiceId] = @ServiceId) BEGIN
		SET @errorDesc = 'Spid Identity Service does not exist.'
		SET @returnValue = -2
		RETURN
	END


	BEGIN TRANSACTION
		BEGIN TRY
			

			UPDATe [dbo].[Services] 
			set  ExpiresOnUtc =(case @ServiceStatusID when  2 then @ExpiresOnUtc else ExpiresOnUtc end),
			ActivatedOnUtc = (case @ServiceStatusID when  2 then @OnUtc else ActivatedOnUtc end),
			DeactivatedOnUtc = (case @ServiceStatusID when  6 then @OnUtc else DeactivatedOnUtc end),	
			ServiceStatusID = @ServiceStatusID,
			ServiceDeliveryMessage = @ServiceDeliveryMessage,
			ServiceDeliveryStatusID = (case @ServiceStatusID when  2 then 1 when 6 then 1 else null end),
			ServiceDeliveryOnUtc = (case @ServiceStatusID when  2 then @OnUtc when 6 then @OnUtc else null end)
			where ServiceID = @ServiceID

			DECLARE  @parentServiceId INT 

			SELECT   @parentServiceId = ParentServiceID 
			  FROM   [Services] 
			 WHERE   [ServiceID] = @ServiceID

			IF @parentServiceId IS NOT NULL AND @ServiceStatusID = 2 AND @ExpiresOnUtc IS NOT NULL BEGIN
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