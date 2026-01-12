<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #UsedParameters# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' - Language: <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> - Channel: <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #> ========================================================== */');
DELETE FROM [UsedParameters] 
      WHERE [NotificationID] = @NotificationID 
        AND [LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> 
        AND [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;
