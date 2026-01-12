SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_UpdateContentDeliveryData')
	DROP PROCEDURE [dbo].[USP_Notifications_UpdateContentDeliveryData]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_UpdateContentDeliveryData]
	@DeliveryDataID INT,
	@UserName NVARCHAR(50),
	@TemplatedContent NVARCHAR(MAX) = NULL,
	@TemplatedTitle NVARCHAR(1000) = NULL,
	@CleanBaseTemplatedContent BIT = 0
AS
BEGIN

	UPDATE  [DeliveryData]
	   SET  [TemplatedContent] = ISNULL(@TemplatedContent, [TemplatedContent])
		   ,[TemplatedTitle] = ISNULL(@TemplatedTitle, [TemplatedTitle])
		   ,[BaseTemplatedContent] = (CASE WHEN @CleanBaseTemplatedContent = 1 THEN NULL ELSE [BaseTemplatedContent] END)
		   ,[ModifiedBy] = @UserName
		   ,[ModifiedOnUtc] = GETUTCDATE()
	 WHERE  [DeliveryDataID] = @DeliveryDataID

END
GO

COMMIT TRAN
GO
