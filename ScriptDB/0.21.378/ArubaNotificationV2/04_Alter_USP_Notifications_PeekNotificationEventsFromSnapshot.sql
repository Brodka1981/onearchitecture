SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PeekNotificationEventsFromSnapshot')
	DROP PROCEDURE [dbo].[USP_Notifications_PeekNotificationEventsFromSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PeekNotificationEventsFromSnapshot]
	@Limit INT
AS	
BEGIN

	SELECT TOP (@Limit)
	   ne.[NotificationEventID]
      ,ne.[ServiceTypeCode]
      ,ne.[NotificationTypeCode]
      ,ne.[Priority]
      ,ne.[MaxRetries]
      ,ne.[CompanyID]
      ,ne.[CustomerID]
      ,ne.[OrderID]
      ,ne.[ServiceID]
	  ,ne.[ContractCode]
	  ,ne.[UniqueContextCode]
      ,ne.[CustomInfo]
      ,ne.[CreatedOnUtc]
      ,ne.[CreatedBy]
	  ,ne.[LanguageIsoCode]

	  ,(    /*
			Get NotificationEventParameters XML for NotificationEventParametersCollection object
			(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/NotificationEventParametersCollection.cs)
			*/
			SELECT TOP 1 (
				SELECT
				   [NotificationEventID]
				  ,[ParameterName]
				  ,[ParameterValue]
				  ,[ParameterTypeID]
				  ,[ToObfuscate]
				  ,[CreatedOnUtc]
				  ,[CreatedBy]
				FROM [NotificationEventParameters]
				WHERE [NotificationEventID] = ne.[NotificationEventID]
				FOR XML PATH('NotificationEventParameter'), TYPE
			) FOR XML PATH('Items'), ROOT('NotificationEventParametersCollection')
	   ) [NotificationEventParameters]

      ,nes.[DeliveryDataCount]
	  ,nes.[ToDelete]

	  FROM [NotificationEvents] ne
	  INNER JOIN [NotificationEventsSnapshot] nes ON ne.[NotificationEventID] = nes.[NotificationEventID]
	ORDER BY nes.[NotificationEventID]

END
GO

COMMIT TRAN
GO
