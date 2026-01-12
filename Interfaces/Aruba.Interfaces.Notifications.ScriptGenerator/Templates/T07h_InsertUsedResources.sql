<#@ template language="C#" inherits="Base" #>

<# foreach (var usedResource in ViewModel.CurrentNotification.CurrentTemplate.UsedResources) { #>

INSERT INTO  [UsedResources] ([NotificationID],[LanguageID],[ChannelID],[ResourceName])
     VALUES (
        @NotificationID
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
        ,<#= SQL(usedResource.Name) #>);

<# } #>
