USE [ArubaDelivery]

UPDATE [ServiceExpiryNotificationConfiguration] SET [UserDataSourceIdentifier] = '[Technorail].[dbo].[USP_GetCustomerServiceContacts]' WHERE ProductCode = 'SD' AND ProductType = 1 AND DefaultLanguageCode = 'IT'