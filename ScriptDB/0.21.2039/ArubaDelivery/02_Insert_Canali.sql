USE ArubaDelivery

GO
IF NOT Exists (Select top 1 1 from [ArubaDelivery].[dbo].[ServiceExpiryNotificationChannel] WHERE [ProductCode] in ('FD','FR'))
BEGIN

	Insert into [ArubaDelivery].[dbo].[ServiceExpiryNotificationChannel](
	   [ChannelType]
      ,[ProductCode]
      ,[AN2CompanyId]
      ,[AN2ServiceType]
      ,[AN2NotificationTypeSingle]
      ,[AN2NotificationTypeMultiple]
      ,[SendOnWeekDays]
      ,[SendBetweenHours]
      ,[IsEnabled]
	 ) VALUES
	 ('SMS','FD',1,'ExpiringServices','ExpiringServices_FD','ExpiringServices_FD','MON-FRI','08:00-18:00',1),
	 ('SMS','FR',1,'ExpiringServices','ExpiringServices_FR','ExpiringServices_FR','MON-FRI','08:00-18:00',1)

END
