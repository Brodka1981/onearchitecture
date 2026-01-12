SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetNotificationEventByDeliveryID')
	DROP PROCEDURE dbo.GetNotificationEventByDeliveryID
GO



CREATE PROCEDURE [dbo].[GetNotificationEventByDeliveryID]
	@DeliveryID uniqueidentifier
AS
BEGIN


 SELECT NotificationEvent.NotificationEventID,Notification.NotificationID,NotificationEvent.CompanyID,
	   NotificationEvent.CustomerID,NotificationEvent.NotifiedOnUtc,NotificationEvent.IsRead,
	   NotificationEvent.IsExpired,NotificationEvent.OrderID,Notification.ServiceTypeID,
	   NotificationEvent.ServiceID,Notification.Description,Notification.NotificationTypeID,
	   Notification.ProductFamilyID,Notification.ProductID,
	   ServiceTypes.ServiceTypeName, D.IsCopy, d.Recipient, D.Sender, D.Title, D.StatusID,D.Content, D.ID as DeliveryID, NotificationEvent.OrderCode 

  FROM [dbo].[NotificationEvent] as NotificationEvent inner join 
	   [dbo].[Notification] Notification on NotificationEvent.NotificationID=Notification.NotificationID left join				  
	   [dbo].[ServiceTypes] ServiceTypes on ServiceTypes.ServiceTypeID=Notification.ServiceTypeID 
	   inner join [dbo].[DeliverData] D on NotificationEvent.NotificationEventID = D.NotificationEventID
 WHERE (@DeliveryID is null or D.ID = @DeliveryID)	  
		

END 

GO



COMMIT