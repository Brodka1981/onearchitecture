<#@ template language="C#" inherits="Base" #>

<# foreach (var usedSnippet in ViewModel.CurrentNotification.CurrentTemplate.UsedSnippets) { #>

INSERT INTO  [UsedSnippets] ([NotificationID],[LanguageID],[ChannelID],[SnippetName],[Parameters])
     VALUES (
        @NotificationID
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
        ,<#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
        ,<#= SQL(usedSnippet.Name) #>
        ,<#= usedSnippet.Parameters #>);

<# } #>