SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]
	GO
		
	DECLARE @existingCloudAccountNotificationId INT = (SELECT NotificationID 
														  FROM [dbo].[Notification]
														  WHERE NotificationTypeID = (SELECT NotificationTypeID 
																					  FROM [dbo].[NotificationTypes]
														  							  WHERE NotificationTypeDescription = N'Promotional Cloud Email Existing CloudAccount') AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	
	DECLARE @notExistingCloudAccountNotificationId INT = (SELECT NotificationID 
													   FROM [dbo].[Notification]
													   WHERE NotificationTypeID = (SELECT NotificationTypeID 
																				   FROM [dbo].[NotificationTypes]
																				   WHERE NotificationTypeDescription = N'Promotional Cloud Email Not Existing CloudAccount') AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)

    
    DECLARE @orderSavedNotificationID INT = (SELECT NotificationID 
                                             FROM [dbo].[Notification] 
                                             WHERE  NotificationTypeID = (SELECT NotificationTypeID 
                                                                         FROM [dbo].[NotificationTypes]
											 							WHERE NotificationTypeDescription = N'Dedicated Server Order Saved') 
                                             AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
    
    DECLARE @managedOrderSavedNotificationID INT = (SELECT NotificationID 
                                                    FROM [dbo].[Notification] 
                                                    WHERE  NotificationTypeID = (SELECT NotificationTypeID 
                                                                                FROM [dbo].[NotificationTypes]
                                                                                WHERE NotificationTypeDescription = N'Dedicated Server Managed and Webmatrix Order saved') 
                                                    AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
                                                    
                                                    
    UPDATE [dbo].[AdditionalNotifications] SET [MustHavePrvCons] = 0 WHERE [AdditionalNotificationID] = @existingCloudAccountNotificationId AND [MasterNotificationID] = @orderSavedNotificationID
    UPDATE [dbo].[AdditionalNotifications] SET [MustHavePrvCons] = 0 WHERE [AdditionalNotificationID] = @existingCloudAccountNotificationId AND [MasterNotificationID] = @managedOrderSavedNotificationID
    UPDATE [dbo].[AdditionalNotifications] SET [MustHavePrvCons] = 0 WHERE [AdditionalNotificationID] = @notExistingCloudAccountNotificationId AND [MasterNotificationID] = @orderSavedNotificationID
    UPDATE [dbo].[AdditionalNotifications] SET [MustHavePrvCons] = 0 WHERE [AdditionalNotificationID] = @notExistingCloudAccountNotificationId AND [MasterNotificationID] = @managedOrderSavedNotificationID
    
COMMIT
GO
