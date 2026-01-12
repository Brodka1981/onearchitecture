USE ArubaDelivery

GO
IF NOT Exists (Select top 1 1 from [ArubaDelivery].[dbo].[ServiceExpiryNotificationWindow] WHERE [ProductCode] in ('FD','FR'))
BEGIN

	Insert into [ArubaDelivery].[dbo].[ServiceExpiryNotificationWindow] (
		[ChannelType],[ProductCode],[WindowID],[Threshold],[Duration]
	 ) VALUES
	 ('SMS','FD',NEWID(),-10,7),
	 ('SMS','FR',NEWID(),-10,7)

END
