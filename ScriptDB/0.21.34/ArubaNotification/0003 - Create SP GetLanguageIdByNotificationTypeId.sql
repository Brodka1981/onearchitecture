USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLanguageIdByNotificationTypeId')
	DROP PROCEDURE [dbo].[GetLanguageIdByNotificationTypeId]
GO

CREATE PROCEDURE [dbo].[GetLanguageIdByNotificationTypeId]
	@NotificationTypeId int,
	@IsoCode nvarchar(50)
AS
BEGIN
	DECLARE @LanguageId int
	
	SELECT @LanguageId = L.[LanguageID]
    FROM [ArubaNotification].[dbo].[Languages] AS L 
    INNER JOIN [ArubaNotification].[dbo].[NotificationTemplate] as NT ON NT.[LanguageID] = L.[LanguageID]
    INNER JOIN [ArubaNotification].[dbo].[Notification] AS N ON NT.[NotificationID] = N.[NotificationID]
    INNER JOIN [ArubaNotification].[dbo].[NotificationTypes] AS NTY ON NTY.[NotificationTypeID] = N.[NotificationTypeID] 
    WHERE L.IsoCode = @IsoCode
    AND NTY.[NotificationTypeID] = @NotificationTypeId 

  IF @LanguageId IS NULL
  BEGIN
	  SELECT @LanguageId = L.[LanguageID]
	  FROM [ArubaNotification].[dbo].[Languages] AS L 
	  INNER JOIN [ArubaNotification].[dbo].[NotificationTemplate] as NT ON NT.[LanguageID] = L.[LanguageID]
	  INNER JOIN [ArubaNotification].[dbo].[Notification] AS N ON NT.[NotificationID] = N.[NotificationID]
	  INNER JOIN [ArubaNotification].[dbo].[NotificationTypes] AS NTY ON NTY.[NotificationTypeID] = N.[NotificationTypeID] 
	  WHERE L.IsoCode = 'default'
	  AND NTY.[NotificationTypeID] = @NotificationTypeId 
  END
  
  SELECT @LanguageId
	
END
GO

COMMIT TRAN
