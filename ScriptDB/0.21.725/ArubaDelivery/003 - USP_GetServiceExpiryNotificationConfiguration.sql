SET XACT_ABORT ON
BEGIN TRAN
 
USE [ArubaDelivery]
GO
 
IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'GetServiceExpiryNotificationConfiguration')
    DROP PROCEDURE [dbo].[GetServiceExpiryNotificationConfiguration]
GO
 
CREATE PROCEDURE [dbo].[GetServiceExpiryNotificationConfiguration]
    @errorDesc NVARCHAR(MAX) OUT,
    @returnValue INT OUT
AS
BEGIN
	
	SELECT 
		con.[ProductCode]
    ,	con.[ProductType]
	,	cha.[ChannelType]
	,	win.[WindowID]
    ,	con.[UserDataSourceType]
    ,	con.[UserDataSourceIdentifier]
    ,	con.[ServiceDataSourceType]
    ,	con.[ServiceDataSourceIdentifier]
    ,	con.[DefaultLanguageCode]
	,	cha.[SendOnWeekDays]
	,	cha.[SendBetweenHours]
	,	win.[Threshold]
	,	win.[Duration]
	,	his.[ExecutionDate]
  FROM [dbo].[ServiceExpiryNotificationConfiguration] con
  INNER JOIN [dbo].[ServiceExpiryNotificationChannel] cha ON con.ProductCode = cha.ProductCode
  INNER JOIN [dbo].[ServiceExpiryNotificationWindow] win 
	ON cha.ProductCode = win.ProductCode 
	AND cha.ChannelType = win.ChannelType
  LEFT JOIN [dbo].[ServiceExpiryNotificationHistory] his 
	ON win.ProductCode = his.ProductCode 
	AND win.ChannelType = his.ChannelType 
	AND win.WindowID = his.WindowID
  WHERE cha.[IsEnabled] = 1
 
   SET @returnValue = 1
END
GO
 
COMMIT TRAN
GO