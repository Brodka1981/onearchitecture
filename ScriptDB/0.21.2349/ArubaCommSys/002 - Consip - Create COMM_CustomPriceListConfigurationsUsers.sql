USE [ArubaCommSys]
GO

IF NOT EXISTS (select 1 from sys.tables T where T.name = 'COMM_CustomPriceListConfigurationsUsers')
BEGIN
	CREATE TABLE [dbo].[COMM_CustomPriceListConfigurationsUsers](
		[CustomPriceListConfigurationsUsersId] [int] IDENTITY(1,1) NOT NULL,
		[CustomPriceListConfigurationId] [int] NOT NULL,
		[Login] [varchar](50) NOT NULL,
		[ValidityBeginUtc] [datetime] NOT NULL,
		[ValidityEndUtc] [datetime] NULL,
	 CONSTRAINT [PK_COMM_CustomPriceListConfigurationsUsers] PRIMARY KEY CLUSTERED 
	(
		[CustomPriceListConfigurationsUsersId] ASC
	) ON [PRIMARY],
	 CONSTRAINT [UC_CustomPriceListConfigurationsUsers] UNIQUE NONCLUSTERED 
	(
		[Login] ASC,
		[ValidityBeginUtc] ASC
	) ON [PRIMARY]
	) ON [PRIMARY]
	

	ALTER TABLE [dbo].[COMM_CustomPriceListConfigurationsUsers]  WITH CHECK ADD FOREIGN KEY([CustomPriceListConfigurationId])
	REFERENCES [dbo].[COMM_CustomPriceListConfiguration] ([CustomPriceListConfigurationId])
END
GO

