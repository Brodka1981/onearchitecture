
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationConfiguration' AND COLUMN_NAME = 'UserDataSourceType' AND DATA_TYPE = 'int')
BEGIN
	UPDATE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration]
	SET UserDataSourceType = 1
	
	ALTER TABLE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration] ALTER COLUMN UserDataSourceType INT NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationConfiguration' AND COLUMN_NAME = 'ServiceDataSourceType' AND DATA_TYPE = 'int')
BEGIN
	UPDATE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration]
	SET ServiceDataSourceType = 1
	
	ALTER TABLE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration] ALTER COLUMN ServiceDataSourceType INT NOT NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ServiceExpiryNotificationConfiguration' AND COLUMN_NAME = 'ProductType' AND DATA_TYPE = 'int')
BEGIN
	UPDATE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration]
	SET ProductType = 1
	
	ALTER TABLE [ArubaDelivery].[dbo].[ServiceExpiryNotificationConfiguration] ALTER COLUMN ProductType INT NOT NULL;
END


