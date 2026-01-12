<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #NotificationTemplateAttachments# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' - Language: <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> - Channel: <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #> ========================================================== */');
DELETE FROM @Attachments;
