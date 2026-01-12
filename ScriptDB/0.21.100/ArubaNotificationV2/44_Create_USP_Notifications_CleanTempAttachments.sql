SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_CleanTempAttachments')
	DROP PROCEDURE [dbo].[USP_Notifications_CleanTempAttachments]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_CleanTempAttachments]
	@Limit INT,
	@TempFilesExpireMinutes INT = 30
AS
BEGIN
	
	DECLARE @ToDelete TABLE (
				[TempAttachmentID] INT NOT NULL,
				[FileID] UNIQUEIDENTIFIER NOT NULL,
				[FilePath] NVARCHAR(1000) NOT NULL,
				[FileName] NVARCHAR(1000) NOT NULL,
				[NotificationEventID] INT NULL)

	INSERT INTO @ToDelete (
		    [TempAttachmentID]
		   ,[FileID]
		   ,[FilePath]
		   ,[FileName]
		   ,[NotificationEventID])
	(
	SELECT TOP(@Limit)
	       a.[TempAttachmentID]
	      ,a.[FileID]
	      ,a.[FilePath]
	      ,a.[FileName]
	      ,a.[NotificationEventID]
	  FROM   [TemporaryAttachments] a
 LEFT JOIN   [NotificationEvents] e
		ON a.[NotificationEventID] = e.[NotificationEventID]
	 WHERE (a.[NotificationEventID] IS NOT NULL AND e.[NotificationEventID] IS NULL) /* Notification just removed by Sync */
		OR (
			  a.[NotificationEventID] IS NULL /* Unused Attachments */
			AND DATEADD(MI, @TempFilesExpireMinutes, a.[CreatedOnUtc]) < GETUTCDATE() /* And Expired */
		   )
	)

	/* Delete from Temporary Attachments */
	DELETE FROM [TemporaryAttachments] WHERE [TempAttachmentID] IN (SELECT [TempAttachmentID] FROM @ToDelete)

	/* Retrieve removed records */
	SELECT  [TempAttachmentID]
		   ,[FileID]
		   ,[FilePath]
		   ,[FileName]
		   ,[NotificationEventID]
	  FROM  @ToDelete

END
GO

COMMIT TRAN
GO
