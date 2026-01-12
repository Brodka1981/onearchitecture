<#@ template language="C#" inherits="Base" #>

<# foreach (var attachment in ViewModel.CurrentNotification.CurrentTemplate.Attachments) { #>

INSERT INTO @Attachments ([Path]) VALUES (<#= UnicodeData(SQL(attachment.Path)) #>);

<# } #>
