USE ArubaDelivery

GO
IF NOT Exists (Select top 1 1 from [ArubaDelivery].[dbo].[ServiceExpiryNotificationChannelRecipient] WHERE [ProductCode] in ('FD','FR'))
BEGIN

	Insert into [ArubaDelivery].[dbo].[ServiceExpiryNotificationChannelRecipient] (
		[ChannelType],[ProductCode],[RecipientCode],[Index]
	 ) VALUES
	 ('SMS','FD','OwnerCell',1),
	 ('SMS','FD','OwnerPhone',2),
	 ('SMS','FR','OwnerCell',1),
	 ('SMS','FR','OwnerPhone',2)

END