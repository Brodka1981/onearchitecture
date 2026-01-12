USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetActiveAdditionalNotifications')
    DROP PROCEDURE dbo.[GetActiveAdditionalNotifications]
GO

CREATE PROCEDURE [dbo].[GetActiveAdditionalNotifications]
	@NotificationID INT
AS
BEGIN

SELECT N.[NotificationID]
      ,N.[Description]
      ,N.[CompanyID]
      ,N.[NotificationTypeID]
      ,N.[ProductFamilyID]
      ,N.[ProductID]
      ,N.[CreatedOnUtc]
      ,N.[CreatedBy]
      ,N.[ModifiedOnUtc]
      ,N.[ModifiedBy]
      ,N.[ServiceTypeID]
      ,N.[BrandID]
      ,N.[DefaultSender]
	  ,AN.[MustHavePrvCons]
	  ,AN.[ValidIf]
	  ,AN.[NotValidIf]
  FROM [dbo].[Notification] N
  JOIN [dbo].[AdditionalNotifications] AN ON AN.AdditionalNotificationID = N.NotificationID
 WHERE 
	AN.MasterNotificationID = @NotificationID
	AND GETDATE() BETWEEN StartDate AND EndDate
    
END
GO
