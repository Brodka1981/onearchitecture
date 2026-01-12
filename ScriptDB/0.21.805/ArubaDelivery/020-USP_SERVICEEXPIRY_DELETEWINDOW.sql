USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_DeleteWindow]    Script Date: 17/03/2021 10:04:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_DeleteWindow')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_DeleteWindow]
GO
 


CREATE PROCEDURE [dbo].[USP_ServiceExpiry_DeleteWindow]
	@ChannelType NVARCHAR(50),
	@ProductCode NVARCHAR(50),
	@WindowID UNIQUEIDENTIFIER
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceExpiryNotificationWindow] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [WindowID] = @WindowID)
	BEGIN
		RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_WINDOW|Window does not exist.', 16, 1);
		RETURN;
	END

	DELETE [ServiceExpiryNotificationWindow] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [WindowID] = @WindowID

END
GO


