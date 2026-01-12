USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
	
	IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SubConservationServicesDocFlyImport]') AND type in (N'U'))
	BEGIN

		CREATE TABLE [dbo].[SubConservationServicesDocFlyImport](
		[ID] [int] IDENTITY(1,1) NOT NULL,
		[UserName] [varchar](150) NOT NULL,
		[ExpireDate] [datetime] NULL,
		[Email] [varchar](50) NULL,
		[Enabled] [bit] NOT NULL,
		[ServiceId] [int] NULL,
	 CONSTRAINT [PK_SubConservationServicesDocFlyImport] PRIMARY KEY CLUSTERED 
	(
		[ID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
GO