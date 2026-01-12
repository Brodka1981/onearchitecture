SET XACT_ABORT ON
BEGIN TRAN
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PriceLists]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PriceLists](
		[PriceListID] [int] NOT NULL,
		[DateBeginValidity] [datetime] NOT NULL,
		[DateEndValidity] [datetime] NULL,
		[Version] [varchar](50) NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_PriceLists] PRIMARY KEY CLUSTERED 
	(
		[PriceListID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_ProductFamilies]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_ProductFamilies](
		[ProductFamilyID] [int] NOT NULL,
		[Name] [varchar](50) NOT NULL,
		[StatusID] [int] NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_ProductFamily] PRIMARY KEY CLUSTERED 
	(
		[ProductFamilyID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_DiscountPlans]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_DiscountPlans](
		[DiscountPlanID] [int] NOT NULL,
		[DateBeginValidity] [datetime] NOT NULL,
		[DateEndValidity] [datetime] NULL,
		[DiscountPercent] [decimal](2, 2) NULL,
		[DiscountMinus] [decimal](18, 2) NULL,
		[DiscountFinalPrice] [decimal](18, 2) NULL,
		[Version] [varchar](50) NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_DiscountPlans] PRIMARY KEY CLUSTERED 
	(
		[DiscountPlanID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Categories]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_Categories](
		[CategoryID] [int] NOT NULL,
		[Description] [varchar](max) NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
		[ParentCategoryID] [int] NULL,
	 CONSTRAINT [PK_COMM_Categories] PRIMARY KEY CLUSTERED 
	(
		[CategoryID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Packages]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_Packages](
		[PackageID] [int] NOT NULL,
		[Description] [varchar](max) NOT NULL,
		[StatusID] [int] NOT NULL,
		[Version] [varbinary](50) NULL,
		[IsStandalone] [bit] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_Packages] PRIMARY KEY CLUSTERED 
	(
		[PackageID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PackageRelations]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PackageRelations](
		[PackageID_From] [int] NOT NULL,
		[PackageID_To] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_PackageRelations] PRIMARY KEY CLUSTERED 
	(
		[PackageID_From] ASC,
		[PackageID_To] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_DiscountPlansPackages]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_DiscountPlansPackages](
		[DiscountPlanPackageID] [int] NOT NULL,
		[DiscountPlanID] [int] NOT NULL,
		[PackageID] [int] NOT NULL,
		[QtyMin] [int] NULL,
		[QtyMax] [int] NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_DiscountPlansPackages] PRIMARY KEY CLUSTERED 
	(
		[DiscountPlanPackageID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Articles]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_Articles](
		[ArticleID] [int] NOT NULL,
		[Description] [varchar](max) NOT NULL,
		[StatusID] [int] NOT NULL,
		[Version] [varchar](50) NULL,
		[MinQty] [int] NULL,
		[MaxQty] [int] NULL,
		[QtyAvailable] [int] NULL,
		[MaxQuantityForCustomer] [int] NULL,
		[CategoryID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_Article] PRIMARY KEY CLUSTERED 
	(
		[ArticleID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_Products]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_Products](
		[ProductID] [int] NOT NULL,
		[Description] [varchar](50) NOT NULL,
		[StatusID] [int] NULL,
		[ProductFamilyID] [int] NOT NULL,
		[PackageID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_Product] PRIMARY KEY CLUSTERED 
	(
		[ProductID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PriceListsDiscountPlans]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PriceListsDiscountPlans](
		[PriceListID] [int] NOT NULL,
		[DiscountPlanID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_PriceListsDiscountPlans] PRIMARY KEY CLUSTERED 
	(
		[PriceListID] ASC,
		[DiscountPlanID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PriceListElements]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PriceListElements](
		[PriceListelementID] [int] NOT NULL,
		[StatusID] [int] NOT NULL,
		[BillingTypeID] [int] NOT NULL,
		[PackageID] [int] NOT NULL,
		[PriceListID] [int] NOT NULL,
		[Version] [varchar](50) NULL,
		[ActivationPrice] [bit] NOT NULL,
		[Price] [decimal](18, 2) NULL,
		[PriceTypeID] [int] NOT NULL,
		[DateBeginValidity] [date] NOT NULL,
		[DateEndValidity] [date] NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_PriceListElements] PRIMARY KEY CLUSTERED 
	(
		[PriceListelementID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PackagesArticles]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PackagesArticles](
		[PackegeID] [int] NOT NULL,
		[ArticleID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
		[Quantity] [int] NULL,
		[ReferencePackageID] [int] NULL,
		[IsMandatory] [bit] NULL,
 	CONSTRAINT [PK_Package] PRIMARY KEY CLUSTERED 
	(
		[PackegeID] ASC,
		[ArticleID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_PriceListElementsDiscountPlans]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_PriceListElementsDiscountPlans](
		[PriceListElementID] [int] NOT NULL,
		[DiscountPlanID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_COMM_PriceListElementsDiscountPlans] PRIMARY KEY CLUSTERED 
	(
		[PriceListElementID] ASC,
		[DiscountPlanID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_ArticleRelations]') AND type = N'U')
BEGIN

	
	CREATE TABLE [dbo].[COMM_ArticleRelations](
		[ArticleRelationsID] [int] NOT NULL,
		[PackageID] [int] NOT NULL,
		[IsAddonFor] [int] NULL,
		[IsUpgradeFor] [int] NULL,
		[IsDowngradeFor] [int] NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
		[ReplacementPackageID] [int] NULL,
		[IsForSameArticle] [bit] NULL,
 	CONSTRAINT [PK_ArticleRelations] PRIMARY KEY CLUSTERED 
	(
		[ArticleRelationsID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[COMM_ArticleConfigs]') AND type = N'U')
BEGIN

	CREATE TABLE [dbo].[COMM_ArticleConfigs](
		[ArticleConfigID] [int] NOT NULL,
		[ArticleID] [int] NOT NULL,
		[MinMandatory] [int] NULL,
		[MaxMandatory] [int] NULL,
		[CategoryID] [int] NOT NULL,
		[CreatedOnUtc] [datetime] NULL,
		[CreatedBy] [varchar](64) NULL,
		[ModifiedOnUtc] [datetime] NULL,
		[ModifiedBy] [varchar](64) NULL,
	 CONSTRAINT [PK_ArticleConfig] PRIMARY KEY CLUSTERED 
	(
		[ArticleConfigID] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

END

GO
COMMIT
GO


