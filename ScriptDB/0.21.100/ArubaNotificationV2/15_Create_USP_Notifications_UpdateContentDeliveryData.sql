SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UpdateContentDeliveryData')
	DROP PROCEDURE [dbo].[USP_Notifications_UpdateContentDeliveryData]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UpdateContentDeliveryData]
	@DeliveryDataID INT,
	@UserName NVARCHAR(50),
	@TemplatedContent NVARCHAR(MAX)
AS
BEGIN
	
	UPDATE  [DeliveryData]
	   SET  [TemplatedContent] = @TemplatedContent
		   ,[ModifiedBy] = @UserName
		   ,[ModifiedOnUtc] = GETUTCDATE()
	 WHERE  [DeliveryDataID] = @DeliveryDataID

END
GO

COMMIT TRAN
GO
