USE [ArubaConfig]
GO

/****** Object:  Table [dbo].[CacheManager]    Script Date: 12/12/2014 10:56:41 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CacheManager]') AND type in (N'U'))
BEGIN

	CREATE TABLE [dbo].[CacheManager](
		[CacheName] [varchar](50) NOT NULL,
		[CompanyCode] [varchar](50) NULL,
		[BrandCode] [varchar](50) NULL,
		[CacheDate] [datetime] NOT NULL
	) ON [PRIMARY]
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[CacheManager]') AND name = N'IX_CacheManager')
CREATE UNIQUE NONCLUSTERED INDEX [IX_CacheManager] ON [dbo].[CacheManager] 
(
	[CacheName] ASC,
	[CompanyCode] ASC,
	[BrandCode] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
GO


