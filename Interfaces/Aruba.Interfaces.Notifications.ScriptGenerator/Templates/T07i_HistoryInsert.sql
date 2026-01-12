<#@ template language="C#" inherits="Base" #>

IF(@HistoryInsert = 1)
BEGIN
	PRINT ('/* Insert record in History */');
	EXEC [dbo].[USP_Notifications_InsertNotificationTemplateHistory] @NotificationID, <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>, <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;
END
