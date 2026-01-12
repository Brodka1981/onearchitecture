USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.ServiceNotificationTypes') AND type = N'U')
BEGIN

	CREATE TABLE dbo.ServiceNotificationTypes
	(
		ServiceNotificationTypeId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_ServiceNotificationTypes PRIMARY KEY CLUSTERED (ServiceNotificationTypeId ASC)
	)

	INSERT INTO dbo.ServiceNotificationTypes (ServiceNotificationTypeId, Name) VALUES
		(1, 'EndContract')

END
GO
