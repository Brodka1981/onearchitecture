SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryStatuses]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[DeliveryStatuses] (
		[StatusID] [INT] NOT NULL,
		[Name] [VARCHAR](100) NOT NULL,
		CONSTRAINT [PK_DeliveryStatuses] PRIMARY KEY CLUSTERED ([StatusID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	INSERT INTO [dbo].[DeliveryStatuses] ([StatusID], [Name])
	VALUES
	(1, 'Queued'),
	(2, 'Delivering'),
	(3, 'Delivered'),
	(4, 'Failed')

END
GO

COMMIT
GO