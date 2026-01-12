<#@ template language="C#" inherits="Base" #>

<# foreach (var notification in ViewModel.EnumerateNotifications()) { #>

INSERT INTO @ReleaseNotifications ([ServiceTypeCode], [NotificationTypeCode]) 
	VALUES (<#= SQL(notification.ServiceType.Code) #>, <#= SQL(notification.NotificationType.Code) #>);

<# } #>
