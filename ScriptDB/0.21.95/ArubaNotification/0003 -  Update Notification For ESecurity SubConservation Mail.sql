USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	DECLARE @defaultSender VARCHAR(255) 
	SET @defaultSender = N'Aruba Pec <comunicazioni@staff.aruba.it>'
		
	UPDATE [dbo].[Notification]
	SET [DefaultSender] = @defaultSender
	WHERE [NotificationID] = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 72 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	UPDATE [dbo].[Notification]
	SET [DefaultSender] = @defaultSender
	WHERE [NotificationID] = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 73 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	UPDATE [dbo].[Notification]
	SET [DefaultSender] = @defaultSender
	WHERE [NotificationID] = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 77 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	UPDATE [dbo].[Notification]
	SET [DefaultSender] = @defaultSender
	WHERE [NotificationID] = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 92 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	UPDATE [dbo].[Notification]
	SET [DefaultSender] = @defaultSender
	WHERE [NotificationID] = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 93 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
COMMIT
GO
