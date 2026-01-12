SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetWindowDetails')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetWindowDetails]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetWindowDetails]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@WindowID UNIQUEIDENTIFIER
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceExpiryNotificationWindow] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [WindowID] = @WindowID)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_WINDOW|Window does not exist.', 16, 1);
        RETURN;
    END
 
    SELECT 
		[ChannelType]
	   ,[ProductCode]
	   ,[WindowID]
	   ,[Threshold]
	   ,[Duration]
	FROM [ServiceExpiryNotificationWindow]
     WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [WindowID] = @WindowID
END
GO
 
COMMIT TRAN
GO