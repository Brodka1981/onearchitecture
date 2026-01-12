SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_GetChannelDetails')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelDetails]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_GetChannelDetails]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50)
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [ServiceExpiryNotificationChannel] WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_NON_EXISTING_CHANNEL|Channel does not exist.', 16, 1);
        RETURN;
    END
 
    SELECT 
		[ChannelType]
	   ,[ProductCode]
	   ,[AN2CompanyId]
	   ,[AN2ServiceType]
	   ,[AN2NotificationTypeSingle]
	   ,[AN2NotificationTypeMultiple]
	   ,[SendOnWeekDays]
	   ,[SendBetweenHours]
	   ,[IsEnabled]
	FROM [ServiceExpiryNotificationChannel]
     WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode
END
GO
 
COMMIT TRAN
GO