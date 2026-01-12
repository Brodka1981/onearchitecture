SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_DeleteMasterTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_DeleteMasterTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_DeleteMasterTemplate]
	@MasterTemplateID INT,
	@Note NVARCHAR(250),
	@UserName NVARCHAR(50),
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	IF NOT EXISTS (SELECT TOP 1 1 FROM [MasterTemplates] WHERE [MasterTemplateID] = @MasterTemplateID AND [StatusID] != 4 /* Deleted */)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
		RETURN;
	END


	BEGIN TRANSACTION

	BEGIN TRY

		DELETE [MasterTemplateUsedResources] WHERE [MasterTemplateID] = @MasterTemplateID
		DELETE [MasterTemplateUsedSnippets] WHERE [MasterTemplateID] = @MasterTemplateID

		
		UPDATE [MasterTemplates]
		   SET [StatusID] = 4 /* Deleted */
			  ,[Note] = @Note
			  ,[ModifiedOnUtc] = GETUTCDATE()
			  ,[ModifiedBy] = @UserName
		 WHERE [MasterTemplateID] = @MasterTemplateID


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML](@MasterTemplateID);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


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
