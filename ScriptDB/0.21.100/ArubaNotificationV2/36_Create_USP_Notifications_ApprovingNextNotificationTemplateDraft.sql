SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_ApprovingNextNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_ApprovingNextNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_ApprovingNextNotificationTemplateDraft]
AS
BEGIN
	
	BEGIN TRANSACTION

	BEGIN TRY

		/* Select first Draft to Approve */
		DECLARE @NotificationTemplateDraftID INT

		SELECT TOP(1)
			   @NotificationTemplateDraftID = [NotificationTemplateDraftID]
		  FROM [NotificationTemplateDrafts] WITH (UPDLOCK, READPAST) /* Lock record prevent concurrency */
		 WHERE [StatusID] = 4 /* Approved */
		   AND [PostponedToUtc] <= GETUTCDATE()
	  ORDER BY [PostponedToUtc]


		/* Set Approving Status */
		UPDATE [NotificationTemplateDrafts]
		   SET [StatusID] = 3 /* Approving */
			  ,[ModifiedOnUtc] = GETUTCDATE()
		 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID


		/* Retrieve record */
		SELECT d.[NotificationTemplateDraftID]
			  ,d.[NotificationID]
			  ,d.[LanguageID]
			  ,d.[ChannelID]
			  ,d.[FormatID]
			  ,d.[TemplateTitle]
			  ,d.[TemplateContent]
			  ,d.[CreatedOnUtc]
			  ,d.[CreatedBy]
			  ,d.[ModifiedOnUtc]
			  ,d.[ModifiedBy]
			  ,d.[StatusID]
			  ,d.[Note]
			  ,d.[Attachments]
			  ,d.[PostponedToUtc]
		  FROM [NotificationTemplateDrafts] d
		 WHERE d.[NotificationTemplateDraftID] = @NotificationTemplateDraftID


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
