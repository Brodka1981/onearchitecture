SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'UpdateSpidOtpServiceStatus')
	DROP PROCEDURE [dbo].[UpdateSpidOtpServiceStatus]
GO

CREATE PROCEDURE [dbo].[UpdateSpidOtpServiceStatus]
	@ServiceID INT,
	@ServiceStatusID INT,
	@ExpiresOnUtc DATETIME,
	@ServiceDeliveryMessage VARCHAR(MAX) = NULL,
	@OnUtc DATETIME,
	@By VARCHAR(128),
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
			UPDATE [dbo].[Services] 
			SET  
            ServiceStatusID = @ServiceStatusID,
			ServiceDeliveryMessage = @ServiceDeliveryMessage,            
            ExpiresOnUtc = (   
                        CASE @ServiceStatusID 
                            WHEN 2 THEN @ExpiresOnUtc 
                            ELSE ExpiresOnUtc 
                        END),
			ActivatedOnUtc = (
                        CASE @ServiceStatusID 
                            WHEN 2 THEN @OnUtc 
                            ELSE ActivatedOnUtc 
                        END),
			DeactivatedOnUtc = (
                        CASE @ServiceStatusID 
                            WHEN 6 THEN @OnUtc 
                            ELSE DeactivatedOnUtc 
                        END),	

			ServiceDeliveryStatusID = (
                        CASE @ServiceStatusID 
                            WHEN 2 THEN 1 
                            WHEN 6 THEN 1 
                            ELSE NULL 
                            END),
			ServiceDeliveryOnUtc = (
                        CASE @ServiceStatusID 
                            WHEN 2 THEN @OnUtc 
                            WHEN 6 THEN @OnUtc 
                            ELSE NULL 
                        END)
			WHERE ServiceID = @ServiceID
			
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

		DECLARE @ErrorMessage NVARCHAR(4000), 
                @ErrorSeverity INT, 
                @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), 
               @ErrorSeverity = ERROR_SEVERITY(), 
               @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

		END CATCH
	END
GO

COMMIT TRAN
GO
