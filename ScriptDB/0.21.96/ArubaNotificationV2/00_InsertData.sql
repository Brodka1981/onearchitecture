SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM [DeliveryProviderTypes] WHERE [ProviderTypeID] = 2)
BEGIN

	INSERT INTO [DeliveryProviderTypes]([ProviderTypeID], [ChannelID], [ProviderName], [CreatedOnUtc], [CreatedBy])
	VALUES
	(2, 2, 'ArubaSMS', GETUTCDATE(), 'system')

END
GO


COMMIT
GO
