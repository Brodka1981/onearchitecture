SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

DECLARE @UsedParametersType SYSNAME;

SELECT @UsedParametersType = TYPE_NAME(system_type_id) 
  FROM sys.columns 
 WHERE [name] = 'UsedParameters'
   AND [object_id] = OBJECT_ID('[dbo].[NotificationTemplateDrafts]')

IF (@UsedParametersType = 'varchar')
BEGIN
	ALTER TABLE [dbo].[NotificationTemplateDrafts] ALTER COLUMN [UsedParameters] NVARCHAR(MAX) NULL;

	/*
	Update UsedParameters with UsedParametersCollection XML
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev5/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/UsedParametersCollection.cs)
	*/
	UPDATE [dbo].[NotificationTemplateDrafts]
	   SET [UsedParameters] = (
				SELECT TOP 1 (
					SELECT  [ID] AS [ParameterName],
							0 AS [ParameterTypeID]
					FROM fnSplitter([UsedParameters], '|')
					FOR XML PATH('UsedParameter'), TYPE
				) FOR XML PATH('Items'), ROOT('UsedParametersCollection')
			)

END

COMMIT TRAN
GO
