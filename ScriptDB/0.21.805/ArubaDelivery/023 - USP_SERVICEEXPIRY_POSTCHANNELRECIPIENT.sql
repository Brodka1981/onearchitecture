SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PostChannelRecipient')
    DROP PROCEDURE [dbo].USP_ServiceExpiry_PostChannelRecipient
GO
 
CREATE PROCEDURE [dbo].USP_ServiceExpiry_PostChannelRecipient
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@RecipientCode NVARCHAR(150),
	@Index INT
AS
BEGIN
     
    IF EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationChannelRecipient] WHERE [ProductCode] = @ProductCode AND [ChannelType] = @ChannelType AND [RecipientCode] = @RecipientCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CHANNEL_RECIPIENT_ALREADY_EXISTS|ChannelRecipient already exists for the same product code and channeltype adn recipient code.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[ServiceExpiryNotificationChannelRecipient]
           (
		   [ChannelType]
		   ,[ProductCode]
           ,[RecipientCode]
           ,[Index])
     VALUES
           (@ChannelType
		   ,@ProductCode
           ,@RecipientCode
           ,@Index)


END
GO
 
COMMIT TRAN
GO