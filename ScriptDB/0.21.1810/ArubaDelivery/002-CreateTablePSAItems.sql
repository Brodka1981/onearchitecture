USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PSAItems]') AND type in (N'U'))
BEGIN 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[PSAItems](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TicketId] [nvarchar](50) NOT NULL,
	[PSAProcessingStatusId] [int] NOT NULL,
	[Type] [nvarchar](4) NOT NULL,
	[Value] [nvarchar](50) NOT NULL,
	[ErrorDescription] [nvarchar](200) NULL,
	[TicketCreationDate] [datetime] NOT NULL,
	[CreationDate] [datetime] NOT NULL,
	[LastUpdateDate] [datetime] NOT NULL,
	[ProcessingStartDate] [datetime] NULL,
	[ProcessingEndDate] [datetime] NULL,
	[ExpirationDate] [datetime] NOT NULL,
 CONSTRAINT [PK_PSAItems] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[PSAItems]  WITH CHECK ADD  CONSTRAINT [FK_PSAItems_PSAProcessingStatuses] FOREIGN KEY([PSAProcessingStatusId])
REFERENCES [dbo].[PSAProcessingStatuses] ([PSAProcessingStatusId])

ALTER TABLE [dbo].[PSAItems] CHECK CONSTRAINT [FK_PSAItems_PSAProcessingStatuses]
END

