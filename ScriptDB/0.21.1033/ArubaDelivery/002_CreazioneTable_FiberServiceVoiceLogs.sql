USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceVoiceLogs]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[FiberServiceVoiceLogs](
	[LogID] [bigint] IDENTITY(1,1) NOT NULL,
	[FiberServiceAdditionalServiceId] [int] NOT NULL,
	[Timestamp] [datetime] NOT NULL,
	[ActionName] [varchar](250) NOT NULL,
	[RequestInfo] [varchar](max) NULL,
	[IsSuccess] [bit] NOT NULL,
	[ResultMessage] [varchar](max) NULL,
 CONSTRAINT [PK_FiberServiceVoiceLogs] PRIMARY KEY CLUSTERED 
(
	[LogID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

ALTER TABLE [dbo].[FiberServiceVoiceLogs]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceVoiceLogs_FiberServiceAdditionalServices] FOREIGN KEY([FiberServiceAdditionalServiceId])
REFERENCES [dbo].[FiberServiceAdditionalServices] ([FiberServiceAdditionalServiceId])

ALTER TABLE [dbo].[FiberServiceVoiceLogs] CHECK CONSTRAINT [FK_FiberServiceVoiceLogs_FiberServiceAdditionalServices]


END
GO

