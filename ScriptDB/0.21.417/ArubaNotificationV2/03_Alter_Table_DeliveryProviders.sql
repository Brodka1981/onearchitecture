SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO


IF NOT EXISTS(SELECT TOP 1 1 FROM INFORMATION_SCHEMA.COLUMNS 
	WHERE TABLE_NAME = 'DeliveryProviders'
	AND COLUMN_NAME = 'Name')
BEGIN
	
	ALTER TABLE [dbo].[DeliveryProviders] ADD 
		[Name] [varchar] (50) NOT NULL CONSTRAINT [DF_DeliveryProviders_Name] DEFAULT ''

	ALTER TABLE [dbo].[DeliveryProviders] DROP CONSTRAINT [DF_DeliveryProviders_Name]
END
GO


IF EXISTS(SELECT TOP 1 1 FROM [DeliveryProviders] WHERE [Name] = '')
BEGIN
	UPDATE [DeliveryProviders]
	   SET [Name] = 'Aruba Smtp Provider'
	     , [ModifiedBy] = 'Release: "NotificationsV2_Rev11"'
		 , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE [Description] = 'Aruba Smtp Provider'

	UPDATE [DeliveryProviders]
	   SET [Name] = 'Aruba SMS Provider'
	     , [ModifiedBy] = 'Release: "NotificationsV2_Rev11"'
		 , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE [Description] = 'Aruba SMS Provider'

	UPDATE [DeliveryProviders]
	   SET [Name] = 'Aruba Smtp Pec'
	     , [ModifiedBy] = 'Release: "NotificationsV2_Rev11"'
		 , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE [Description] = 'Aruba Smtp Pec'

	ALTER TABLE [dbo].[DeliveryProviders] ADD CONSTRAINT [UK_DeliveryProviders] UNIQUE NONCLUSTERED ([Name] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]

END
GO


COMMIT
GO
