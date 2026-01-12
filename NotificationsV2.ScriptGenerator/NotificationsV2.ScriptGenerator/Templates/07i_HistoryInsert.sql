IF(@HistoryInsert = 1)
BEGIN
	PRINT ('/* Insert record in History */');
	EXEC [dbo].[USP_Notifications_InsertNotificationTemplateHistory] @NotificationID, {0}, {1};
END
