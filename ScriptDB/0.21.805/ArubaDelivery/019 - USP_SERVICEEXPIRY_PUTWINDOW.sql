SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PutWindow')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PutWindow]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PutWindow]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@WindowID UNIQUEIDENTIFIER,
	@Threshold INT,
    @Duration INT
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationWindow] WHERE [ProductCode]  = @ProductCode AND [ChannelType] = @ChannelType AND [WindowID] = @WindowID)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_WINDOW_NOT_EXISTS|No window with the provided ProductCode and ChannelType and WindowID found.', 16, 1);
        RETURN;
    END
	   
	UPDATE [dbo].[ServiceExpiryNotificationWindow]
	 SET [Threshold] = @Threshold
      ,[Duration] = @Duration
    WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode AND [WindowID] = @WindowID

END
GO
 
COMMIT TRAN
GO