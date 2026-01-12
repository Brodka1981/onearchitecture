SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PutChannel')
    DROP PROCEDURE [dbo].[USP_ServiceExpiry_PutChannel]
GO
 
CREATE PROCEDURE [dbo].[USP_ServiceExpiry_PutChannel]
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@AN2CompanyId NVARCHAR(150),
	@AN2ServiceType NVARCHAR(150),
    @AN2NotificationTypeSingle NVARCHAR(150),
	@AN2NotificationTypeMultiple NVARCHAR(150),
	@SendOnWeekDays NVARCHAR(150),
	@SendBetweenHours NVARCHAR(50),
    @IsEnabled BIT
AS
BEGIN
     
    IF NOT EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationChannel] WHERE [ProductCode]  = @ProductCode AND [ChannelType] = @ChannelType)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CHANNEL_NOT_EXISTS|No channel with the provided ProductCode and ChannelType found.', 16, 1);
        RETURN;
    END
	   
	UPDATE [dbo].[ServiceExpiryNotificationChannel]
	 SET [AN2CompanyId] = @AN2CompanyId
      ,[AN2ServiceType] = @AN2ServiceType
      ,[AN2NotificationTypeSingle] = @AN2NotificationTypeSingle
      ,[AN2NotificationTypeMultiple] = @AN2NotificationTypeMultiple
      ,[SendOnWeekDays] = @SendOnWeekDays
      ,[SendBetweenHours] = @SendBetweenHours
	  ,[IsEnabled] = @IsEnabled
    WHERE [ChannelType] = @ChannelType AND [ProductCode] = @ProductCode 

END
GO
 
COMMIT TRAN
GO