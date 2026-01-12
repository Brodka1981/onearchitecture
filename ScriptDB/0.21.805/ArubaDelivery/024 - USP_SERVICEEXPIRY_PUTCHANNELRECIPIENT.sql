SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PutChannelRecipient')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PutChannelRecipient]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PutChannelRecipient]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@RecipientCode NVARCHAR(150),
	@Index INT
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationChannelRecipient] WHERE [ProductCode]  = @ProductCode AND [ChannelType] = @ChannelType AND [RecipientCode] = @RecipientCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CHANNEL_RECIPIENT_NOT_EXISTS|No channel recipient with the provided ProductCode and ChannelType and RecipientCode found.', 16, 1);
        RETURN;
    END
	   
	UPDATE [dbo].[ServiceExpiryNotificationChannelRecipient]
	 SET [Index] = @Index
    WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode  AND [RecipientCode] = @RecipientCode

END
GO
 
COMMIT TRAN
GO