SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceTypeProviders]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ServiceTypeProviders] (
        [ServiceTypeProviderID] [INT] IDENTITY(1,1) NOT NULL,
		[ServiceTypeID] [INT] NOT NULL,
        [ProviderID] [INT] NOT NULL, 
        [Sender] [VARCHAR] (255) NULL, 
        [CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL, 
        [ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_ServiceTypeProviders] PRIMARY KEY CLUSTERED ([ServiceTypeProviderID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY],
		CONSTRAINT [UK_ServiceTypeProviders] UNIQUE NONCLUSTERED ([ServiceTypeID] ASC, [ProviderID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[ServiceTypeProviders] WITH CHECK ADD CONSTRAINT [FK_ServiceTypeProviders_ServiceTypes] FOREIGN KEY ([ServiceTypeID])
	REFERENCES [dbo].[ServiceTypes] ([ServiceTypeID])
	ALTER TABLE [dbo].[ServiceTypeProviders] CHECK CONSTRAINT [FK_ServiceTypeProviders_ServiceTypes] 

	ALTER TABLE [dbo].[ServiceTypeProviders] WITH CHECK ADD CONSTRAINT [FK_ServiceTypeProviders_DeliveryProviders] FOREIGN KEY ([ProviderID])
	REFERENCES [dbo].[DeliveryProviders] ([ProviderID])
	ALTER TABLE [dbo].[ServiceTypeProviders] CHECK CONSTRAINT [FK_ServiceTypeProviders_DeliveryProviders] 

END
GO

COMMIT
GO
