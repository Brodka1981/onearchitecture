USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetServiceExpiryNotificationConfiguration]    Script Date: 07/04/2021 15:34:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[GetServiceExpiryNotificationConfiguration]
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
	,	his.[LastExecutionDate]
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


