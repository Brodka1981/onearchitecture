SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryProviders]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DeliveryProviders] (
        [ProviderID] [INT] IDENTITY(1,1) NOT NULL,
        [ProviderTypeID] [INT] NOT NULL, 
		[Description] [NVARCHAR] (255) NOT NULL,
        [ProviderConfig] [NVARCHAR] (MAX) NOT NULL, 
        [CreatedOnUtc] [DATETIME] NOT NULL, 
        [CreatedBy] [NVARCHAR] (50) NOT NULL,
		[ModifiedOnUtc] [DATETIME] NULL, 
        [ModifiedBy] [NVARCHAR] (50) NULL,
		CONSTRAINT [PK_DeliveryProviders] PRIMARY KEY CLUSTERED ([ProviderID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	   ALTER TABLE [dbo].[DeliveryProviders] WITH CHECK 
	ADD CONSTRAINT [FK_DeliveryProviders_DeliveryProviderTypes] 
	   FOREIGN KEY ([ProviderTypeID])
		REFERENCES [dbo].[DeliveryProviderTypes] ([ProviderTypeID])

	   ALTER TABLE [dbo].[DeliveryProviders] 
  CHECK CONSTRAINT [FK_DeliveryProviders_DeliveryProviderTypes] 

END
GO

COMMIT
GO
