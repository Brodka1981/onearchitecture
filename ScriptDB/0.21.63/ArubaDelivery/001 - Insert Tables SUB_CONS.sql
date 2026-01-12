USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[SubConservationServices]    Script Date: 11/07/2016 17:55:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS(SELECT 1 FROM sys.Objects WHERE  Object_id = OBJECT_ID(N'dbo.SubConservationServices') AND Type = N'U')
BEGIN
	
	CREATE TABLE [dbo].[SubConservationServices](
		[ServiceId] [int] NOT NULL,
		[NClasses] [int] NOT NULL,
		[NGBStorage] [int] NOT NULL,
		[NUsers] [int] NOT NULL,
		[NArchives] [int] NOT NULL,
		[PECAddress] [varchar](150) NULL,
		[UserName] [varchar](150) NULL,
		[Duration] [int] NULL,
	 CONSTRAINT [PK_SubConservationServices] PRIMARY KEY CLUSTERED 
	(
		[ServiceId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
	SET ANSI_PADDING OFF

	ALTER TABLE [dbo].[SubConservationServices]  WITH CHECK ADD  CONSTRAINT [FK_SubConservationServices_Services] FOREIGN KEY([ServiceId])
	REFERENCES [dbo].[Services] ([ServiceID])
	
	ALTER TABLE [dbo].[SubConservationServices] CHECK CONSTRAINT [FK_SubConservationServices_Services]
	
END

GO



