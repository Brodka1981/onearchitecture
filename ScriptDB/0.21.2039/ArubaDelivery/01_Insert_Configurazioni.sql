USE ArubaDelivery

GO
IF NOT Exists (Select top 1 1 from [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration] WHERE [ProductCode] in ('FD','FR'))
BEGIN

	Insert into [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration] (
		[ProductCode]
      ,[ProductName]
      ,[ProductType]
      ,[UserDataSourceType]
      ,[UserDataSourceIdentifier]
      ,[ServiceDataSourceType]
      ,[ServiceDataSourceIdentifier]
      ,[DefaultLanguageCode]
	 ) VALUES
	 ('FD','Firma digitale',1,1,'[Technorail].[dbo].[USP_GetCustomerServiceContacts]',1,'[Technorail].[dbo].[USP_GetServicesToNotify_FD]','IT'),
	 ('FR','Firma remota',1,1,'[Technorail].[dbo].[USP_GetCustomerServiceContacts',1,'[Technorail].[dbo].[USP_GetServicesToNotify_FR]','IT')

END
