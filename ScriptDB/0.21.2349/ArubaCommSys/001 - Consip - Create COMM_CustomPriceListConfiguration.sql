USE [ArubaCommSys]
GO

IF NOT EXISTS (select 1 from sys.tables T where T.name = 'COMM_CustomPriceListConfiguration')
BEGIN
	CREATE TABLE [dbo].[COMM_CustomPriceListConfiguration](
		[CustomPriceListConfigurationId] [int] IDENTITY(1,1) NOT NULL,
		[Description] [varchar](250) NOT NULL,
		[Code] [varchar](50) NOT NULL,
		[PriceListId] [int] NOT NULL,
		[ValidityBeginUtc] [datetime] NOT NULL,
		[ValidityEndUtc] [datetime] NULL,
		[ValidityRenewEndUtc] [datetime] NULL,
		[ValidityUpgradeEndUtc] [datetime] NULL,
		[MaxExpireUtc] [datetime] NULL,
		[ValidityFirstPurchaseEndUtc] [datetime] NULL,
		[AllowedDurationPeriods] [varchar](50) NULL,
		[DisableAutoRenew] [bit] NOT NULL DEFAULT 0,
		CONSTRAINT PK_COMM_CustomPriceListConfiguration_CustomPriceListConfigurationId PRIMARY KEY CLUSTERED (CustomPriceListConfigurationId ASC) ON [PRIMARY]
	) ON [PRIMARY]
END
GO