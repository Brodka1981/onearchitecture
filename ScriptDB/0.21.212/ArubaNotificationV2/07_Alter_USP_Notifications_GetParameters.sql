SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetParameters')
	DROP PROCEDURE [dbo].[USP_Notifications_GetParameters]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetParameters]
	@NotificationID INT
AS
BEGIN

  SELECT  p.[NotificationID]
         ,p.[ParameterName]
         ,p.[ParameterTypeID]
         ,p.[IsMandatory]
		 ,p.[ToObfuscate]
         ,p.[CreatedOnUtc]
         ,p.[CreatedBy]
         ,p.[ModifiedOnUtc]
         ,p.[ModifiedBy]
		 ,p.[Note]
		 , (SELECT  COUNT(*) 
			  FROM  [UsedParameters] 
			 WHERE  [NotificationID] = p.[NotificationID] 
			   AND  [ParameterName] = p.[ParameterName]
			   AND  (   [ParameterTypeID] = p.[ParameterTypeID] OR (
						   p.[ParameterTypeID] IN (1 /* String */, 2 /* Int */, 3 /* DateTime */)
						AND  [ParameterTypeID] = 0
					    )
			         )
		  ) [Occurrences]
    FROM    [Parameters] p
   WHERE  p.[NotificationID] = @NotificationID

END
GO

COMMIT TRAN
GO
