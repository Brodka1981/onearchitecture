USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[ServiceOrdersToProcess]    Script Date: 26/07/2016 11:20:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.ServiceOrdersToProcess') AND Type = N'U')
BEGIN

	CREATE TABLE [dbo].[ServiceOrdersToProcess] (
		[ServiceId] [int] NOT NULL,
		[OrderId] [int] NOT NULL,
		[InProcessing] [bit] NOT NULL,
		[ProcessingStartedOn] [datetime] NULL,
		[Processed] [bit] NOT NULL,
		[ProcessedDate] [datetime] NULL,
		CONSTRAINT [PK_ServiceOrders] PRIMARY KEY CLUSTERED ([ServiceId] ASC, [OrderId] ASC) 
		WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) 
		ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD  CONSTRAINT [DF_ServiceOrders_InProcessing]  DEFAULT ((0)) FOR [InProcessing]
	
	ALTER TABLE [dbo].[ServiceOrdersToProcess] ADD  CONSTRAINT [DF_ServiceOrders_Processed]  DEFAULT ((0)) FOR [Processed]
	
	ALTER TABLE [dbo].[ServiceOrdersToProcess]  WITH CHECK ADD  CONSTRAINT [FK_ServiceOrders_Services] FOREIGN KEY([ServiceId])
	REFERENCES [dbo].[Services] ([ServiceID])
	
	ALTER TABLE [dbo].[ServiceOrdersToProcess] CHECK CONSTRAINT [FK_ServiceOrders_Services]
	
END
GO


