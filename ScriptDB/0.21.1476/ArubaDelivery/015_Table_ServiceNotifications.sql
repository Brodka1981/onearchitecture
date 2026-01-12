USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.ServiceNotifications') AND type = N'U')
BEGIN

	CREATE TABLE dbo.ServiceNotifications
	(
		NotificationId INT NOT NULL IDENTITY(1, 1),
		ServiceId INT NOT NULL,
		ServiceNotificationTypeId INT NOT NULL,
		NotificationKey VARCHAR(200) NOT NULL,
		ServiceNotificationStatusId INT NOT NULL,
		SentAtUtc DATETIME NOT NULL,
		SendErrorMessage VARCHAR(MAX) NULL,

		CONSTRAINT PK_ServiceNotifications PRIMARY KEY CLUSTERED (NotificationId ASC),
		CONSTRAINT FK_ServiceNotifications_ServiceId FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
		CONSTRAINT FK_ServiceNotifications_ServiceNotificationTypeId FOREIGN KEY (ServiceNotificationTypeId) REFERENCES ServiceNotificationTypes(ServiceNotificationTypeId),
		CONSTRAINT FK_ServiceNotifications_ServiceNotificationStatusId FOREIGN KEY (ServiceNotificationStatusId) REFERENCES ServiceNotificationStatuses(ServiceNotificationStatusId)
	)

	CREATE UNIQUE NONCLUSTERED INDEX IX_ServiceNotifications_ServiceId_ServiceNotificationTypeId_NotificationKey ON dbo.ServiceNotifications
	(
		ServiceId ASC,
		ServiceNotificationTypeId ASC,
		NotificationKey ASC
	)

END
GO
