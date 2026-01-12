USE [ArubaDelivery]
GO

/****** Object:  Table [dbo].[Office365DomainConfigurationTypes]    Script Date: 19/12/2016 12:09:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Office365CountryCultures') AND type in (N'U'))
BEGIN
	CREATE TABLE [Office365CountryCultures](
		[CultureId] [int] IDENTITY(1,1) NOT NULL,
		[CultureName] [nvarchar](10) NOT NULL,
		[DisplayName] [nvarchar](100) NOT NULL,
		[CountryISO2] [nvarchar](2) NOT NULL,
		[CountryOrder] [int] NULL,
	CONSTRAINT [PK_Office365CountryCultures] PRIMARY KEY CLUSTERED 
	(
		[CultureId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE UNIQUE NONCLUSTERED INDEX IX_Office365CountryCultures_CultureName ON Office365CountryCultures
	(
		CultureName
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

END
GO

SET ANSI_PADDING OFF
GO