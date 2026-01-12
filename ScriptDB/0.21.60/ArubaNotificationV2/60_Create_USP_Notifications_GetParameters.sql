SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

 -- 12/07/2016 11:22:21 --

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetParameters')
	DROP PROCEDURE [dbo].[USP_Notifications_GetParameters]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetParameters]
	@NotificationID INT
AS
BEGIN

  SELECT   [NotificationID]
         , [ParameterName]
         , [ParameterTypeID]
         , [IsMandatory]
		 , [ToObfuscate]
         , [CreatedOnUtc]
         , [CreatedBy]
         , [ModifiedOnUtc]
         , [ModifiedBy]
    FROM   [Parameters]
   WHERE   [NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
