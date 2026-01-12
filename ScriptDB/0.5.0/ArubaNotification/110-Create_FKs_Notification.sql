BEGIN TRANSACTION

USE [ArubaNotification]

/*
************* FK Notification *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Notification_NotificationTypes')
BEGIN
	ALTER TABLE [dbo].[Notification]  WITH CHECK ADD  CONSTRAINT [FK_Notification_NotificationTypes] FOREIGN KEY([NotificationTypeID])
	REFERENCES [dbo].[NotificationTypes] ([NotificationTypeID])


	ALTER TABLE [dbo].[Notification] CHECK CONSTRAINT [FK_Notification_NotificationTypes]
END 
GO


/*
************* FK NotificationEvent *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEvent_Notification')
BEGIN
	ALTER TABLE [dbo].[NotificationEvent]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEvent_Notification] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notification] ([NotificationID])


	ALTER TABLE [dbo].[NotificationEvent] CHECK CONSTRAINT [FK_NotificationEvent_Notification]
END 
GO


/*
************* FK NotificationEventParameters *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEventParameters_NotificationEvent')
BEGIN
	ALTER TABLE [dbo].[NotificationEventParameters]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEventParameters_NotificationEvent] FOREIGN KEY([NotificationEventID])
	REFERENCES [dbo].[NotificationEvent] ([NotificationEventID])


	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_NotificationEvent]
END 
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_NotificationEventParameters_Parameters')
BEGIN
	ALTER TABLE [dbo].[NotificationEventParameters]  WITH CHECK ADD  CONSTRAINT [FK_NotificationEventParameters_Parameters] FOREIGN KEY([NotificationID], [ParameterName])
	REFERENCES [dbo].[Parameters] ([NotificationID], [ParameterName])


	ALTER TABLE [dbo].[NotificationEventParameters] CHECK CONSTRAINT [FK_NotificationEventParameters_Parameters]
END 
GO


/*
************* FK Parameters *************
*/
IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Parameters_Notification')
BEGIN
	ALTER TABLE [dbo].[Parameters]  WITH CHECK ADD  CONSTRAINT [FK_Parameters_Notification] FOREIGN KEY([NotificationID])
	REFERENCES [dbo].[Notification] ([NotificationID])


	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_Notification]
END 
GO

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
    WHERE CONSTRAINT_NAME = 'FK_Parameters_ParameterTypes')
BEGIN
	ALTER TABLE [dbo].[Parameters]  WITH CHECK ADD  CONSTRAINT [FK_Parameters_ParameterTypes] FOREIGN KEY([ParameterTypeID])
	REFERENCES [dbo].[ParameterTypes] ([ParameterTypeID])


	ALTER TABLE [dbo].[Parameters] CHECK CONSTRAINT [FK_Parameters_ParameterTypes]
END
GO


COMMIT

GO