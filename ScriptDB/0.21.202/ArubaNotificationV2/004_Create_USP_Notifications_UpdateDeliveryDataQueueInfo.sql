SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UpdateDeliveryDataQueueInfo')
	DROP PROCEDURE [dbo].[USP_Notifications_UpdateDeliveryDataQueueInfo]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UpdateDeliveryDataQueueInfo]
	@DeliveryDataID INT,
	@ParentMessageID INT
AS
BEGIN
	
	UPDATE [DeliveryData]
	   SET [ParentMessageID] = @ParentMessageID
	 WHERE [DeliveryDataID] = @DeliveryDataID

END
GO

COMMIT TRAN
GO
