SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetChannelRecipientDetails')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelRecipientDetails]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelRecipientDetails]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@RecipientCode NVARCHAR(150)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceExpiryNotificationChannelRecipient] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [RecipientCode] = @RecipientCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CHANNEL_RECIPIENT|Channel Recipient does not exist.', 16, 1);
        RETURN;
    END
 
    SELECT 
		[ChannelType]
	   ,[ProductCode]
	   ,[RecipientCode]
	   ,[Index]
	FROM [ServiceExpiryNotificationChannelRecipient]
     WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [RecipientCode] = @RecipientCode
END
GO
 
COMMIT TRAN
GO