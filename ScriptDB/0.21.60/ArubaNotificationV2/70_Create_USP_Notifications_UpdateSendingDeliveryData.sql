SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UpdateSendingDeliveryData')
	DROP PROCEDURE [dbo].[USP_Notifications_UpdateSendingDeliveryData]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UpdateSendingDeliveryData]
	@DeliveryDataID INT,
	@StatusID INT,
	@UserName NVARCHAR(50),
	@Retries INT = NULL,
	@ParentMessageID INT = NULL
AS
BEGIN
	
	UPDATE  d
	   SET  [StatusID] = @StatusID
		   ,[Retries] = ISNULL(@Retries, d.[Retries])
		   ,[ParentMessageID] = ISNULL(@ParentMessageID, d.[ParentMessageID])
		   ,[ModifiedBy] = @UserName
		   ,[ModifiedOnUtc] = GETUTCDATE()
	  FROM  [DeliveryData] d
	 WHERE  [DeliveryDataID] = @DeliveryDataID

END
GO

COMMIT TRAN
GO
