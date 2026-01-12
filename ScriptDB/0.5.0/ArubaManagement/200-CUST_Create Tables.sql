SET XACT_ABORT ON
BEGIN TRAN
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

/*
************* Create CUST_Brands *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Brands]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_Brands](
	[BrandId] [int] NOT NULL,
	[CompanyId] [int] NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[StatusId] [int] NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Brands] PRIMARY KEY CLUSTERED 
(
	[BrandId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_BrandStatus *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_BrandStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_BrandStatus](
	[StatusId] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_BrandStatus] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_Companies *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Companies]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_Companies](
	[CompanyId] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Companies] PRIMARY KEY CLUSTERED 
(
	[CompanyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_CompanyStatus *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CompanyStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CompanyStatus](
	[StatusId] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_CompanyStatus] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_CustomerIdentities *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CustomerIdentities]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CustomerIdentities](
	[CustomerId] [int] NOT NULL,
	[IdentityTypeId] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[FirstName] [nvarchar](50) NULL,
	[LastName] [nvarchar](50) NULL,
	[BusinessName] [nvarchar](100) NULL,
	[BirthDate] [datetime] NULL,
	[Gender] [char](1) NULL,
	[FiscalCode] [nvarchar](50) NULL,
	[VatNumber1] [nvarchar](50) NULL,
	[VatNumber2] [nvarchar](50) NULL,
	[Nationality] [int] NULL,
	[CountryID] [int] NULL,
	[CityID] [int] NULL,
	[City] [nvarchar](50) NULL,
	[Province] [nvarchar](10) NULL,
	[StreetAddress] [nvarchar](100) NULL,
	[StreetNumber] [int] NULL,
	[ZipCode] [nvarchar](20) NULL,
	[BirthCountryID] [int] NULL,
	[BirthCityID] [int] NULL,
	[BirthCity] [nvarchar](50) NULL,
	[BirthProvince] [nvarchar](10) NULL,
	[DocValidityFromDate] [datetime] NULL,
	[DocValidityToDate] [datetime] NULL,
	[DocCertAuthority] [nvarchar](70) NULL,
	[DocTypeId] [int] NULL,
	[DocNumberCode] [nvarchar](50) NULL,
	[PhoneNumber] [nvarchar](20) NULL,
	[MobilePhoneNumber] [nvarchar](20) NULL,
	[FaxNumber] [nvarchar](20) NULL,
	[Email] [nvarchar](255) NULL,
	[SecondaryEmail] [nvarchar](255) NULL,
	[CertifiedEmail] [nvarchar](255) NULL,
	[Skype] [nvarchar](255) NULL,
	[Facebook] [nvarchar](255) NULL,
	[Twitter] [nvarchar](255) NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Identities] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC,
	[IdentityTypeId] ASC,
	[Version] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_CustomerIdentityTypes *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CustomerIdentityTypes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CustomerIdentityTypes](
	[IdentityTypeId] [int] NOT NULL,
	[Description] [nvarchar](100) NOT NULL,
	[Notes] [nvarchar](max) NULL,
 CONSTRAINT [PK_IdentityTypes] PRIMARY KEY CLUSTERED 
(
	[IdentityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO

/*
************* Create CUST_CustomerNotes *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CustomerNotes]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CustomerNotes](
	[CustomerId] [int] NOT NULL,
	[Date] [datetime] NOT NULL,
	[Text] [nvarchar](max) NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Notes] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC,
	[Date] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END
GO

/*
************* Create CUST_Customers *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Customers]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_Customers](
	[CustomerId] [int] IDENTITY(1,1) NOT NULL,
	[CompanyId] [int] NULL,
	[UserName] [nvarchar](50) NULL,
	[BrandId] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[PaymentTypeId] [int] NULL,
	[AutomaticRenew] [bit] NOT NULL,
	[FullFillmentAutomaticRenew] [bit] NOT NULL,
	[CustomerTypeID] [int] NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_CustomerStatus *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CustomerStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CustomerStatus](
	[StatusId] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Status] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_Operators *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Operators]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_Operators](
	[OperatorId] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NULL,
	[CompanyId] [int] NOT NULL,
	[StatusId] [int] NOT NULL,
	[FirstName] [nvarchar](50) NULL,
	[LastName] [nvarchar](50) NULL,
	[PhoneNumber] [nvarchar](20) NULL,
	[MobilePhoneNumber] [nvarchar](20) NULL,
	[FaxNumber] [nvarchar](20) NULL,
	[Email] [nvarchar](255) NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Operators] PRIMARY KEY CLUSTERED 
(
	[OperatorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_OperatorStatus *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_OperatorStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_OperatorStatus](
	[StatusId] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_OperatorStatus] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_Users *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Users]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[Username] [nvarchar](50) NOT NULL,
	[StatusId] [int] NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifyOnUtc] [datetime] NOT NULL,
	[ModifiedBy] [varchar](64) NOT NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

/*
************* Create CUST_UserStatus *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_UserStatus]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_UserStatus](
	[StatusId] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_UserStatus] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

GO

/*
************* Create CUST_CustomerIdentityCurrents *************
*/
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_CustomerIdentityCurrents]') AND type = N'U')
BEGIN

CREATE TABLE [dbo].[CUST_CustomerIdentityCurrents](
	[CustomerId] [int] NOT NULL,
	[IdentityTypeId] [int] NOT NULL,
	[CurrentVersion] [int] NOT NULL,
 CONSTRAINT [PK_CUST_CustomerIdentityCurrents] PRIMARY KEY CLUSTERED 
(
	[CustomerId] ASC,
	[IdentityTypeId] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

END

GO

COMMIT
GO