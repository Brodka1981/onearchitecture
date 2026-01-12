USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[FiberServiceVoices]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[FiberServiceVoices]
(
	[FiberServiceAdditionalServiceId] [int] NOT NULL,
	[PhoneNumber] [varchar](20) NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[MessageNetUserId] [varchar](20) NULL,
	[MessageNetUri] [varchar](20) NULL,
	[MigrationCode] [varchar](50) NULL,
	[FiberServiceVoiceActivationTypeId] [int] NOT NULL
	CONSTRAINT [PK_FiberServiceVoices] PRIMARY KEY CLUSTERED ([FiberServiceAdditionalServiceId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
)

ALTER TABLE [dbo].[FiberServiceVoices]
	WITH CHECK
	ADD CONSTRAINT [FK_FiberServiceVoices_FiberServiceAdditionalServices]
	FOREIGN KEY ([FiberServiceAdditionalServiceId])
	REFERENCES [dbo].[FiberServiceAdditionalServices] ([FiberServiceAdditionalServiceId])

ALTER TABLE [dbo].[FiberServiceVoices] CHECK CONSTRAINT [FK_FiberServiceVoices_FiberServiceAdditionalServices]

ALTER TABLE FiberServiceVoices WITH CHECK ADD CONSTRAINT FK_FiberServiceVoices_FiberServiceVoiceActivationTypes FOREIGN KEY(FiberServiceVoiceActivationTypeId)
REFERENCES FiberServiceVoiceActivationTypes(FiberServiceVoiceActivationTypeId)

ALTER TABLE FiberServiceVoices CHECK CONSTRAINT FK_FiberServiceVoices_FiberServiceVoiceActivationTypes

END
GO
