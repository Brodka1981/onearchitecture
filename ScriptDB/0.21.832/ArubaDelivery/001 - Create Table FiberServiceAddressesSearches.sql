use ArubaDelivery

IF (NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceAddressesSearches'))
BEGIN    

	CREATE TABLE [dbo].[FiberServiceAddressesSearches](
		[FiberServiceAddressesSearchesId] [int] NOT NULL IDENTITY(1,1),		
		[SearchDate] [datetime] NOT NULL,
		[ProvinceCode] [varchar](10) NULL,
		[City] [varchar](50) NULL,
		[Address] [varchar](100) NULL,
		[AddressNumber] [varchar](20) NULL,
		[ZipCode] [varchar](10) NULL,
		[EGONAddressNumberId] [bigint] NULL,
		[SearchResultSuccess] [bit] NOT NULL,
		[IPAddress] [varchar](16) NULL,
		[ContactFormId] [int] NULL,
		[Login] [varchar](50) NULL,
		[OrderId] [int] NULL,
	 CONSTRAINT [PK_ConnectivityAddressesSearches] PRIMARY KEY CLUSTERED 
	(
		[FiberServiceAddressesSearchesId] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]
	
END