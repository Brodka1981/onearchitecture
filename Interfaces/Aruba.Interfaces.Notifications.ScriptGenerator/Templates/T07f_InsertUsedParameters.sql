<#@ template language="C#" inherits="Base" #>

<# foreach (var usedParameter in ViewModel.CurrentNotification.CurrentTemplate.UsedParameters) { #>

INSERT INTO  [UsedParameters] ([NotificationID],[LanguageID],[ChannelID],[ParameterName],[ParameterTypeID])
     VALUES (
        @NotificationID
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
        ,<#= SQL(usedParameter.Name) #>
        ,<#= usedParameter.TypeID #>);

<# } #>
