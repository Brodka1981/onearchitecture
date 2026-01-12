USE [ArubaConnectivityAddresses]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHGPON_CityAddresses_INITIAL')
BEGIN

	CREATE TABLE [dbo].[FW_FTTHGPON_CityAddresses_INITIAL](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[AddressProvince] [nvarchar](2) NULL,
		[AddressCityName] [nvarchar](50) NULL,
		[AddressPlaceName] [nvarchar](50) NULL,
		[AddressName] [nvarchar](200) NULL,
	 CONSTRAINT [PK_FW_FTTHGPON_CityAddresses_INITIAL] PRIMARY KEY CLUSTERED ([Id] ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHGPON_CityAddressesNumbers_INITIAL')
BEGIN

	CREATE TABLE [dbo].[FW_FTTHGPON_CityAddressesNumbers_INITIAL](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[EGONAddressNumberId] [bigint] NULL,
		[AddressNumber] [varchar](50) NULL,
	 CONSTRAINT [PK_FW_FTTHGPON_CityAddressesNumbers_INITIAL] PRIMARY KEY CLUSTERED ([Id] ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHVULATI_CityAddresses_INITIAL')
BEGIN

	CREATE TABLE [dbo].[FW_FTTHVULATI_CityAddresses_INITIAL](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[AddressProvince] [nvarchar](2) NULL,
		[AddressCityName] [nvarchar](50) NULL,
		[AddressPlaceName] [nvarchar](50) NULL,
		[AddressName] [nvarchar](200) NULL,
	 CONSTRAINT [PK_FW_FTTHVULATI_CityAddresses_INITIAL] PRIMARY KEY CLUSTERED ([Id] ASC))

END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FW_FTTHVULATI_CityAddressesNumbers_INITIAL')
BEGIN

	CREATE TABLE [dbo].[FW_FTTHVULATI_CityAddressesNumbers_INITIAL](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[EGONAddressNumberId] [bigint] NULL,
		[AddressNumber] [varchar](50) NULL,
	 CONSTRAINT [PK_FW_FTTHVULATI_CityAddressesNumbers_INITIAL] PRIMARY KEY CLUSTERED ([Id] ASC))

END

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [NAME] = 'FW_FTTHGPON_CityAddresses')
	CREATE SYNONYM FW_FTTHGPON_CityAddresses FOR FW_FTTHGPON_CityAddresses_INITIAL

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [NAME] = 'FW_FTTHGPON_CityAddressesNumbers')
	CREATE SYNONYM FW_FTTHGPON_CityAddressesNumbers FOR FW_FTTHGPON_CityAddressesNumbers_INITIAL

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [NAME] = 'FW_FTTHVULATI_CityAddresses')
	CREATE SYNONYM FW_FTTHVULATI_CityAddresses FOR FW_FTTHVULATI_CityAddresses_INITIAL

IF NOT EXISTS (SELECT 1 FROM sys.synonyms WHERE [NAME] = 'FW_FTTHVULATI_CityAddressesNumbers')
	CREATE SYNONYM FW_FTTHVULATI_CityAddressesNumbers FOR FW_FTTHVULATI_CityAddressesNumbers_INITIAL
