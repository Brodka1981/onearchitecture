SET XACT_ABORT ON
BEGIN TRAN
   
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_ServiceExpiry_PostChannel')
    DROP PROCEDURE [dbo].USP_ServiceExpiry_PostChannel
GO
 
CREATE PROCEDURE [dbo].USP_ServiceExpiry_PostChannel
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
     
    IF EXISTS(SELECT TOP 1 1 FROM [dbo].[ServiceExpiryNotificationChannel] WHERE [ProductCode] = @ProductCode AND [ChannelType] = @ChannelType)
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_CHANNEL_ALREADY_EXISTS|Channel already exists for the same product code and channeltype.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[ServiceExpiryNotificationChannel]
           (
		   [ChannelType]
		   ,[ProductCode]
           ,[AN2CompanyId]
           ,[AN2ServiceType]
           ,[AN2NotificationTypeSingle]
           ,[AN2NotificationTypeMultiple]
           ,[SendOnWeekDays]
           ,[SendBetweenHours]
           ,[IsEnabled])
     VALUES
           (@ChannelType
		   ,@ProductCode
           ,@AN2CompanyId
           ,@AN2ServiceType
           ,@AN2NotificationTypeSingle
           ,@AN2NotificationTypeMultiple
           ,@SendOnWeekDays
           ,@SendBetweenHours
           ,@IsEnabled)


END
GO
 
COMMIT TRAN
GO