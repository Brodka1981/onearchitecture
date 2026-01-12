SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetSendingDeliveryData')
	DROP PROCEDURE [dbo].[USP_Notifications_GetSendingDeliveryData]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetSendingDeliveryData]
	@DeliveryDataID INT
AS
BEGIN

	SELECT  d.[DeliveryDataID]
		   ,d.[NotificationEventID]
		   ,d.[StatusID]
		   ,d.[ChannelID]
		   ,d.[CertificationTypeID]
		   ,d.[FormatID]
		   ,d.[LanguageID]
		   ,e.[LanguageIsoCode]
		   ,d.[Sender]
		   ,d.[Recipient]
		   ,d.[NotRenderedTemplatedTitle]
		   ,d.[NotRenderedTemplatedContent]
		   ,d.[BaseTemplatedContent]
		   ,d.[Attachments]
		   ,d.[Retries]
		   ,e.[MaxRetries]
		   ,d.[ParentMessageID]
		   ,d.[Error]
	  FROM  [DeliveryData] d WITH(NOLOCK)
INNER JOIN  [NotificationEvents] e WITH(NOLOCK)
		ON  e.[NotificationEventID] = d.[NotificationEventID]
	 WHERE  d.[DeliveryDataID] = @DeliveryDataID

END
GO

COMMIT TRAN
GO
