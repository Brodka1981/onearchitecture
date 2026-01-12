USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.ServiceNotificationStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.ServiceNotificationStatuses
	(
		ServiceNotificationStatusId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

	 	CONSTRAINT PK_ServiceNotificationStatuses PRIMARY KEY CLUSTERED (ServiceNotificationStatusId ASC)
	)

	INSERT INTO dbo.ServiceNotificationStatuses (ServiceNotificationStatusId, Name) VALUES
		(1, 'Sent'),
		(2, 'SentWithError')

END
GO
