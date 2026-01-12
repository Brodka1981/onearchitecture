SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PeekDeliveryDataToBeQueued')
	DROP PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataToBeQueued]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataToBeQueued]
AS
BEGIN
	
	SELECT TOP 1
		   dd.[DeliveryDataID]
		  ,ne.[NotificationEventID]
		  ,ne.[Priority]
		  ,dd.[ChannelID]
		  ,dd.[CertificationTypeID]
		  ,st.[ServiceTypeID]
	 FROM     [DeliveryData] dd
	 JOIN     [NotificationEvents] ne
	   ON  ne.[NotificationEventID] = dd.[NotificationEventID]
	 JOIN     [ServiceTypes] st
	   ON  st.[ServiceTypeCode] = ne.[ServiceTypeCode]
	WHERE  dd.[ParentMessageID] = 0
	  AND  dd.[CreatedOnUtc] < DATEADD(HOUR,-1,GETUTCDATE())
 ORDER BY  dd.[DeliveryDataID]

END
GO

COMMIT TRAN
GO
