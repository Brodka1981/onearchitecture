USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_DeleteChannelRecipient]    Script Date: 17/03/2021 10:04:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_DeleteChannelRecipient')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_DeleteChannelRecipient]
GO
 


CREATE PROCEDURE [dbo].[USP_ServiceExpiry_DeleteChannelRecipient]
	@ChannelType NVARCHAR(50),
	@ProductCode NVARCHAR(50),
	@RecipientCode NVARCHAR(150)
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceExpiryNotificationChannelRecipient] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [RecipientCode] = @RecipientCode)
	BEGIN
		RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CHANNEL_RECIPIENT|Channel Recipient does not exist.', 16, 1);
		RETURN;
	END

	DELETE [ServiceExpiryNotificationChannelRecipient] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [RecipientCode] = @RecipientCode

END
GO


