use ArubaConnectivityAddresses
GO

declare @TableName varchar(255)
SELECT @TableName = TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddressNumbers[_]%' and TABLE_NAME not like ('FiberCityAddressNumbers[_]_[_]%')

if @TableName is not null
begin

	EXEC sp_rename @TableName, 'FiberCityAddressNumbers_1_initial';

	IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FiberCityAddressNumbers')
	begin
			DROP SYNONYM FiberCityAddressNumbers
	end

	-- Create a simple synonym FiberCityAddresses
	exec ('CREATE SYNONYM FiberCityAddressNumbers_1 FOR FiberCityAddressNumbers_1_initial') 

	IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AreaId'
          AND Object_ID = Object_ID(@TableName))
	BEGIN  
	  exec('ALTER TABLE FiberCityAddressNumbers_1_initial ADD AreaId int null')
	END

end


set @TableName = null
SELECT @TableName = TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddresses[_]%' and TABLE_NAME not like ('FiberCityAddresses[_]_[_]%')

if @TableName is not null
begin

	EXEC sp_rename @TableName, 'FiberCityAddresses_1_initial';

	IF  EXISTS (SELECT * FROM sys.synonyms WHERE NAME = 'FiberCityAddresses')
	begin
			DROP SYNONYM FiberCityAddresses
	end

	-- Create a simple synonym FiberCityAddresses
	exec ('CREATE SYNONYM FiberCityAddresses_1 FOR FiberCityAddresses_1_initial') 

end


if not exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddresses[_]1[_]%')
begin

	CREATE TABLE [dbo].[FiberCityAddresses_1_initial](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[IstatCityId] [int] NULL,
		[EGONAddressId] [bigint] NULL,
		[AddressPlaceName] [varchar](50) NULL,
		[AddressName] [varchar](200) NULL,
	 CONSTRAINT [PK_FiberCityAddresses_1_initial] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	exec ('CREATE SYNONYM FiberCityAddresses_1 FOR FiberCityAddresses_1_initial') 

end

if not exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddressNumbers[_]1[_]%')
begin

	CREATE TABLE [dbo].[FiberCityAddressNumbers_1_initial](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[EGONAddressNumberId] [bigint] NULL,
		[AddressNumber] [varchar](50) NULL,
		[BuildingId] [varchar](200) NULL,
		[BuildingStateId] [int] NULL,
		[POP] [varchar](50) NULL,
	 CONSTRAINT [PK_FiberCityAddressNumbers_1_initial] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	exec ('CREATE SYNONYM FiberCityAddressNumbers_1 FOR FiberCityAddressNumbers_1_initial') 

end


if not exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddresses[_]2[_]%')
begin

	CREATE TABLE [dbo].[FiberCityAddresses_2_initial](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[IstatCityId] [int] NULL,
		[EGONAddressId] [bigint] NULL,
		[AddressPlaceName] [varchar](50) NULL,
		[AddressName] [varchar](200) NULL,
	 CONSTRAINT [PK_FiberCityAddresses_2_initial] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	exec ('CREATE SYNONYM FiberCityAddresses_2 FOR FiberCityAddresses_2_initial') 

end

if not exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME like N'FiberCityAddressNumbers[_]2[_]%')
begin

	CREATE TABLE [dbo].[FiberCityAddressNumbers_2_initial](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[EGONAddressId] [bigint] NULL,
		[EGONAddressNumberId] [bigint] NULL,
		[AddressNumber] [varchar](50) NULL,
		[BuildingId] [varchar](200) NULL,
		[BuildingStateId] [int] NULL,
		[POP] [varchar](50) NULL,
	 CONSTRAINT [PK_FiberCityAddressNumbers_2_initial] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	exec ('CREATE SYNONYM FiberCityAddressNumbers_2 FOR FiberCityAddressNumbers_2_initial') 

end

--fix
if exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberCityAddressNumbers_2_initial')
begin

	IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AreaId'
          AND Object_ID = Object_ID('FiberCityAddressNumbers_2_initial'))
	BEGIN  
	  exec('ALTER TABLE FiberCityAddressNumbers_2_initial ADD AreaId int null')
	END

end

if exists (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberCityAddressNumbers_1_initial')
begin

	IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'BuildingStateId'
          AND Object_ID = Object_ID('FiberCityAddressNumbers_1_initial'))
	BEGIN  
	  exec('ALTER TABLE FiberCityAddressNumbers_1_initial ADD BuildingStateId int null')
	END

end
