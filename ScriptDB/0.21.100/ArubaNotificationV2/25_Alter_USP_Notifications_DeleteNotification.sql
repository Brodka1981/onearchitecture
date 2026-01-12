SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteNotification')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteNotification]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteNotification]
	@NotificationID INT,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	IF NOT EXISTS(SELECT * FROM Notifications WHERE NotificationID = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = ServiceTypeID FROM Notifications WHERE NotificationID = @NotificationID

		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


    IF EXISTS(SELECT * FROM [NotificationTemplates] WHERE [NotificationID] = @NotificationID AND [StatusID] != 4 /* Deleted */)
	BEGIN
        RAISERROR('VLD_NOTIFICATION_CANNOT_DELETE_NOTIFICATION_TEMPLATES_EXIST|Cannot delete Notification because Templates still exist.', 16, 1);
        RETURN;
    END

	
	BEGIN TRANSACTION

	BEGIN TRY
		
		DELETE [UsedParameters] WHERE [NotificationID] = @NotificationID
		DELETE [UsedResources] WHERE [NotificationID] = @NotificationID

		DELETE [NotificationTemplateAttachments] WHERE [NotificationID] = @NotificationID
		DELETE [NotificationTemplateHistory] WHERE [NotificationID] = @NotificationID
		DELETE [NotificationTemplates] WHERE [NotificationID] = @NotificationID
		
		DELETE [NotificationSenders] WHERE [NotificationID] = @NotificationID
		DELETE [Parameters] WHERE [NotificationID] = @NotificationID
		DELETE [Notifications] WHERE [NotificationID] = @NotificationID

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
