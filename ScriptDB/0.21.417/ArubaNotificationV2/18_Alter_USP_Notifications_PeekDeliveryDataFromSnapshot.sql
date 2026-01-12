SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PeekDeliveryDataFromSnapshot')
	DROP PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataFromSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataFromSnapshot]
	@Limit INT
AS	
BEGIN
	
	SELECT
		 d.[DeliveryDataID]
		,d.[NotificationEventID]
		,d.[StatusID]
		,d.[ChannelID]
		,d.[CertificationTypeID]
		,d.[FormatID]
		,d.[LanguageID]
		,d.[Sender]
		,d.[Recipient]
		,d.[TemplatedTitle]
		,d.[TemplatedContent]
		,d.[Attachments]
		,d.[Retries]
		,d.[ParentMessageID]
		,d.[Error]
		,d.[CreatedOnUtc]
		,d.[CreatedBy]
		,d.[ModifiedOnUtc]
		,d.[ModifiedBy]
	FROM [DeliveryData] d
	WHERE d.[NotificationEventID] IN (
		SELECT TOP (@Limit) [NotificationEventID]
		FROM [NotificationEventsSnapshot]
		ORDER BY [NotificationEventID]
	)

END
GO

COMMIT TRAN
GO
