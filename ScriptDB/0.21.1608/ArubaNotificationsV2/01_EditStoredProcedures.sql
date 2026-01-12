USE [ArubaNotificationV2]
GO
-- USP_Notifications_GetNotificationParameters
-- USP_Notifications_SendNotification (MOLTO LUNGO, spostato in file : 02_EditProcedure_SendNotification.sql ) 
-- USP_Notifications_CleanTempAttachments

-- ***** no. Fanno riferimento alla colonna ma non al tipo. ****
-- USP_Notifications_PeekDeliveryDataToBeQueued 
-- [USP_Notifications_PeekDeliveryDataFromSnapshot]
-- [USP_Notifications_PeekNotificationEventsFromSnapshot]
-- USP_Notifications_GetSendingDeliveryData
-- USP_Notifications_IsNotificationSent
-- USP_Notifications_TakeNotificationEventsSnapshot
-- USP_Notifications_UploadTempAttachment
-- *** non centra niente. USP_Infrastructure_GetDeliveryDataSnapshot_Result <-- è nv1, ignoro.

-- *********************************************

ALTER PROCEDURE [dbo].[USP_Notifications_GetNotificationParameters]
	@NotificationEventID BIGINT
AS
BEGIN
	
	SELECT [ParameterName], [ParameterValue], [ParameterTypeID], [ToObfuscate]
	  FROM [NotificationEventParameters]
	 WHERE [NotificationEventID] = @NotificationEventID

END
GO



ALTER PROCEDURE [dbo].[USP_Notifications_CleanTempAttachments]
	@Limit INT,
	@TempFilesExpireMinutes INT = 30
AS
BEGIN
	
	DECLARE @ToDelete TABLE (
				[TempAttachmentID] INT NOT NULL,
				[FileID] UNIQUEIDENTIFIER NOT NULL,
				[FilePath] NVARCHAR(1000) NOT NULL,
				[FileName] NVARCHAR(1000) NOT NULL,
				[NotificationEventID] BIGINT NULL)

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