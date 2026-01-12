SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceOrderProcessingErrors]') AND type = N'U')
BEGIN
	CREATE TABLE [dbo].[ServiceOrderProcessingErrors] (
        [ErrorID] [INT] IDENTITY(1,1) NOT NULL, 
        [ServiceId] [INT] NOT NULL,
		[OrderId] [INT] NOT NULL,
		[ErrorMessage] [NVARCHAR](MAX) NOT NULL,
		[CreatedOnUtc] [DATETIME] NOT NULL,
		CONSTRAINT [PK_ServiceOrderProcessingErrors] PRIMARY KEY CLUSTERED ([ErrorID] ASC)
			  WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
			    ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[ServiceOrderProcessingErrors] WITH CHECK ADD CONSTRAINT [FK_ServiceOrderProcessingErrors_ServiceOrdersToProcess] FOREIGN KEY ([ServiceId], [OrderId])
	REFERENCES [dbo].[ServiceOrdersToProcess] ([ServiceId], [OrderId])
	ALTER TABLE [dbo].[ServiceOrderProcessingErrors] CHECK CONSTRAINT [FK_ServiceOrderProcessingErrors_ServiceOrdersToProcess]

END
GO

COMMIT
GO
