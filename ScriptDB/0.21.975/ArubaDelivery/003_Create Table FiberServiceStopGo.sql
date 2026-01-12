USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceStopGo]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[FiberServiceStopGo](
		[FiberServiceStopGoID] [int] IDENTITY(1,1) NOT NULL,
		[ServiceID] [int] NOT NULL,
		[StartDateOnUtc] [datetime] NOT NULL,
		[EndDateOnUtc] [datetime] NOT NULL,
		[CreationDateOnUtc] [datetime] NOT NULL,
		[CancellationDateOnUtc] [datetime] NULL,
		[FiberServiceProfileID] [int] NOT NULL,
		[RadiusProcessedDateOnUtc] [datetime] NULL,
		[RadiusProcessedResponse] [int] NULL,
		[CancellationUser] [varchar](50) NULL,
		[UserRole] [varchar](50) NULL,
		[Discount] [money] NULL,		
		[BilledDateOnUtc] [datetime] NULL,
		[IDOrder] [int] NULL
 CONSTRAINT [PK_FiberServiceStopGo] PRIMARY KEY CLUSTERED 
(
	[FiberServiceStopGoID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[FiberServiceStopGo] ADD  CONSTRAINT [DF_FiberServiceStopGo_CreationDateOnUtc]  DEFAULT (getutcdate()) FOR [CreationDateOnUtc]

ALTER TABLE [dbo].[FiberServiceStopGo]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceStopGo_FiberServiceProfiles] FOREIGN KEY([FiberServiceProfileID])
REFERENCES [dbo].[FiberServiceProfiles] ([FiberServiceProfileId])

ALTER TABLE [dbo].[FiberServiceStopGo] CHECK CONSTRAINT [FK_FiberServiceStopGo_FiberServiceProfiles]

ALTER TABLE [dbo].[FiberServiceStopGo]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceStopGo_FiberServices] FOREIGN KEY([ServiceID])
REFERENCES [dbo].[FiberServices] ([ServiceId])

ALTER TABLE [dbo].[FiberServiceStopGo] CHECK CONSTRAINT [FK_FiberServiceStopGo_FiberServices]
	

END
GO