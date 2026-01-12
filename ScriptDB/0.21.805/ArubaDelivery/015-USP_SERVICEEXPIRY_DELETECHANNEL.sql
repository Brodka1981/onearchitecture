USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[USP_ServiceExpiry_DeleteChannel]    Script Date: 17/03/2021 10:04:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_DeleteChannel')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_DeleteChannel]
GO
 


CREATE PROCEDURE [dbo].[USP_ServiceExpiry_DeleteChannel]
	@ChannelType NVARCHAR(50),
	@ProductCode NVARCHAR(50)
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM [ServiceExpiryNotificationChannel] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode)
	BEGIN
		RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CHANNEL|Channel does not exist.', 16, 1);
		RETURN;
	END

	DELETE [ServiceExpiryNotificationChannel] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode

END
GO


