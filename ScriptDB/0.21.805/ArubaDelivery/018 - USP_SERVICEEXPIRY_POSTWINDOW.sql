SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PostWindow')
    DROP PROCEDURE [dbo].USP_ServiceExpiry_PostWindow
GO
 
CREATE PROCEDURE [dbo].USP_ServiceExpiry_PostWindow
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@WindowID UNIQUEIDENTIFIER,
	@Threshold INT,
    @Duration INT
AS
BEGIN
     
    IF EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationWindow] WHERE [ProductCode] = @ProductCode AND [ChannelType] = @ChannelType AND [WindowID] = @WindowID)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_Window_ALREADY_EXISTS|Window already exists for the same product code and channeltype and windowid.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[ServiceExpiryNotificationWindow]
           (
		   [ChannelType]
		   ,[ProductCode]
           ,[WindowID]
           ,[Threshold]
           ,[Duration])
     VALUES
           (@ChannelType
		   ,@ProductCode
           ,@WindowID
           ,@Threshold
           ,@Duration)


END
GO
 
COMMIT TRAN
GO