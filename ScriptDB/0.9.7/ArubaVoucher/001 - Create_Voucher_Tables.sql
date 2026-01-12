SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO




IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Voucher]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[Voucher](
  ID int IDENTITY(1,1) NOT NULL,
  Version int NOT NULL DEFAULT 1,
  Code varchar(100) NOT NULL,
  Description varchar(2000) NULL,
  ExternalCode varchar(100) NULL,
  AllowOnlyValidRangeRules  bit NOT NULL DEFAULT 0,
  AllowOnlyCompanyRules  bit NOT NULL DEFAULT 0,
  AllowOnlyLoginRules  bit NOT NULL DEFAULT 0,
  AllowOnlySalesAreaRules  bit NOT NULL DEFAULT 0,
  AllowOnlyProductFamilyRules  bit NOT NULL DEFAULT 0,
  AllowOnlyArticleRules  bit NOT NULL DEFAULT 0,
  AllowOnlyPurchaseTypeRules  bit NOT NULL DEFAULT 0,
  AllowPromotionalArticles bit NOT NULL DEFAULT 1,
  DiscountArticleCode varchar(100)  NOT NULL,
	DiscountTypeID int NOT NULL,
	DiscountValue decimal(9, 2) NOT NULL,
	MaxDiscountTypeID int NULL,
	MaxDiscountValue decimal(9, 2) NULL,
	MaxDiscountThresholdActionID int NULL,
	MinDiscountedTypeID int NULL,
	MinDiscountedValue decimal(9, 2) NULL,
	MinDiscountedThresholdActionID  int NULL,
	SameLoginMaxNumberOfUses int NULL,
	MaxNumberOfUses int NULL,
	Deleted  bit NOT NULL DEFAULT 0,
	CreatedOnUtc datetime NOT NULL,
	CreatedBy varchar(100)  NOT NULL, 
  ModifiedOnUtc datetime  NULL,
  ModifiedBy varchar(100)   NULL, 
	DeletedOnUtc datetime  NULL,
	DeletedBy varchar(100)   NULL, 
 CONSTRAINT [PK_Voucher_ID] PRIMARY KEY ([ID])
 )

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_Voucher_Code' AND object_id = OBJECT_ID('Voucher'))
    BEGIN
      CREATE INDEX IX_Voucher_Code ON [dbo].[Voucher] (Code)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherUses_ExternalCode' AND object_id = OBJECT_ID('Voucher'))
    BEGIN
      CREATE INDEX IX_VoucherUses_ExternalCode ON [dbo].[Voucher] (ExternalCode)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_Voucher_Code_Active_Unique' AND object_id = OBJECT_ID('Voucher'))
    BEGIN
      CREATE UNIQUE INDEX IX_Voucher_Code_Active_Unique ON [ArubaVoucher].[dbo].[Voucher]([Code]) WHERE [Deleted] = 0
    END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherUseCount]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherUseCount](
  [ID] uniqueidentifier  NOT NULL,
  [VoucherID] int NOT NULL,
  [CurrentNumberOfUses] int NOT NULL,
 CONSTRAINT [PK_VoucherUseCount_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherUseCount$FK_Voucher_ID] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [Voucher$VoucherID_UNIQUE] UNIQUE ([VoucherID])
 )

END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherUseItem]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherUseItem](
	[ID] uniqueidentifier  NOT NULL,
	[UseID] char(36) NOT NULL,
	[ArticleCode] varchar(100) NOT NULL,
	[ProductFamilyCode] varchar(100) NOT NULL,
	[PurchaseTypeCode]  varchar(100) NOT NULL,
	[IsPromotionalArticle]  bit not NULL default 0,
	[Amount] decimal(9, 2) NOT NULL,
	[IVA] decimal(9, 2) NOT NULL,
 CONSTRAINT [PK_VoucherUseItem_ID] PRIMARY KEY ([ID])
 )

END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherItemUses_VoucherUses_idx' AND object_id = OBJECT_ID('VoucherUseItem'))
    BEGIN
      CREATE INDEX FK_VoucherItemUses_ProductFamily_idx ON [dbo].[VoucherUseItem] ([ProductFamilyCode])
    END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherItemUses_VoucherUses_idx' AND object_id = OBJECT_ID('VoucherUseItem'))
    BEGIN
      CREATE INDEX FK_VoucherItemUses_VoucherUses_idx ON [dbo].[VoucherUseItem] ([UseID])
    END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherUse]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherUse](
  [ID] uniqueidentifier  NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [Username] varchar(100) NULL, 
  [SalesAreaCode] varchar(100) NOT NULL,
  [OrderCode] varchar(100) NOT NULL,  
  [DiscountAmount] decimal(9, 2) NOT NULL,
  [UsedOnUtc] [datetime] NOT NULL,
 CONSTRAINT [PK_VoucherUse_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherUse$FK_VoucherUses_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID])
 )

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherUses_CompanyCode_Username' AND object_id = OBJECT_ID('VoucherUse'))
    BEGIN
      CREATE INDEX IX_VoucherUses_CompanyCode_Username ON [dbo].[VoucherUse] (CompanyCode, Username)
    END
GO
IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherUses_Voucher_idx' AND object_id = OBJECT_ID('VoucherUse'))
    BEGIN
      CREATE INDEX FK_VoucherUses_Voucher_idx ON [dbo].[VoucherUse] ([VoucherID])
    END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherSalesAreaRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherSalesAreaRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [SalesAreaCode] varchar(100) NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherSalesAreaRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherSalesAreaRule$FK_VoucherSalesAreaRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherSalesAreaRule$UX_VoucherSalesAreaRule] UNIQUE 
(
  [CompanyCode],
  [SalesAreaCode],
  [VoucherID]
))

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherSalesAreaRule_CompanyCode_SalesAreaCode' AND object_id = OBJECT_ID('VoucherSalesAreaRule'))
    BEGIN
      CREATE INDEX IX_VoucherSalesAreaRule_CompanyCode_SalesAreaCode ON [dbo].[VoucherSalesAreaRule] (CompanyCode, SalesAreaCode)
    END
GO
IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherSalesAreaRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherSalesAreaRule'))
    BEGIN
      CREATE INDEX FK_VoucherSalesAreaRule_Voucher_idx ON [dbo].[VoucherSalesAreaRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherPurchaseTypeRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherPurchaseTypeRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [PurchaseTypeCode]  varchar(100) NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherPurchaseTypeRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherPurchaseTypeRule$FK_VoucherPurchaseTypeRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherPurchaseTypeRule$UX_VoucherPurchaseTypeRule] UNIQUE 
(
  [VoucherID],
  [PurchaseTypeCode]
))

END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherProductFamilyRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherProductFamilyRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [ProductFamilyCode] varchar(100) NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherProductFamilyRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherProductFamilyRule$FK_VoucherProductFamilyRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherProductFamilyRule$UX_VoucherProductFamilyRule] UNIQUE 
(
  [VoucherID],
  [ProductFamilyCode],
  [CompanyCode]
))

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherProductFamilyRule_CompanyCode_ProductFamilyCode' AND object_id = OBJECT_ID('VoucherProductFamilyRule'))
    BEGIN
      CREATE INDEX IX_VoucherProductFamilyRule_CompanyCode_ProductFamilyCode ON [dbo].[VoucherProductFamilyRule] (CompanyCode, ProductFamilyCode)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherProductFamilyRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherProductFamilyRule'))
    BEGIN
      CREATE INDEX FK_VoucherProductFamilyRule_Voucher_idx ON [dbo].[VoucherProductFamilyRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherPurchaseTypeRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherPurchaseTypeRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [PurchaseTypeCode]  varchar(100) NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherPurchaseTypeRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherPurchaseTypeRule$FK_VoucherPurchaseTypeRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherPurchaseTypeRule$UX_VoucherPurchaseTypeRule] UNIQUE 
(
  [VoucherID],
  [PurchaseTypeCode]
))

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherLoginRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherLoginRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [Username] varchar(100) NOT NULL, 
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherLoginRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherLoginRule$FK_VoucherLoginRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherLoginRule$UX_VoucherLoginRule] UNIQUE 
(
  [VoucherID],
  [Username],
  [CompanyCode]
))

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherLoginRule_CompanyCode_Username_idx' AND object_id = OBJECT_ID('VoucherLoginRule'))
    BEGIN
      CREATE INDEX IX_VoucherLoginRule_CompanyCode_Username_idx ON [dbo].[VoucherLoginRule] (CompanyCode, Username)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherLoginRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherLoginRule'))
    BEGIN
      CREATE INDEX FK_VoucherLoginRule_Voucher_idx ON [dbo].[VoucherLoginRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherCompanyRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherCompanyRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherCompanyRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherCompanyRule$FK_VoucherCompanyRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherCompanyRule$UX_VoucherCompanyRule] UNIQUE 
(
  [VoucherID],
  [CompanyCode]
))

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherCompanyRule_Company_idx' AND object_id = OBJECT_ID('VoucherCompanyRule'))
    BEGIN
      CREATE INDEX FK_VoucherCompanyRule_Company_idx ON [dbo].[VoucherCompanyRule] ([CompanyCode])
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherCompanyRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherCompanyRule'))
    BEGIN
      CREATE INDEX FK_VoucherCompanyRule_Voucher_idx ON [dbo].[VoucherCompanyRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherArticleRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherArticleRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode] varchar(100) NOT NULL, 
  [ArticleCode] varchar(100) NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherArticleRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherArticleRule$FK_VoucherArticleRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID]),
 CONSTRAINT [VoucherArticleRule$UX_VoucherArticleRule] UNIQUE 
(
  [CompanyCode],
  [VoucherID],
  [ArticleCode]
))

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherArticleRule_Company_ArticleCode' AND object_id = OBJECT_ID('VoucherArticleRule'))
    BEGIN
      CREATE INDEX IX_VoucherArticleRule_Company_ArticleCode ON [dbo].[VoucherArticleRule] (CompanyCode, ArticleCode)
    END
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherArticleRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherArticleRule'))
    BEGIN
      CREATE INDEX FK_VoucherArticleRule_Voucher_idx ON [dbo].[VoucherArticleRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherValidityRangeRule]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherValidityRangeRule](
  [ID] int IDENTITY(1,1) NOT NULL,
  [VoucherID] int NOT NULL,
  [ValidityBeginUtc] datetime NOT NULL,
  [ValidityEndUtc] datetime NOT NULL,
  [Allow]  bit NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherValidityRangeRule_ID] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherValidityRangeRule$FK_VoucherValidityRangeRule_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID])
)

END
GO



IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'FK_VoucherValidityRangeRule_Voucher_idx' AND object_id = OBJECT_ID('VoucherValidityRangeRule'))
    BEGIN
      CREATE INDEX FK_VoucherValidityRangeRule_Voucher_idx ON [dbo].[VoucherValidityRangeRule] ([VoucherID])
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherLoginUseCount]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].VoucherLoginUseCount(
  [ID] [uniqueidentifier]  NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode]  varchar(100) NOT NULL, 
  [Username]  varchar(100) NOT NULL, 
  [CurrentNumberOfUses] int NOT NULL DEFAULT 1,
 CONSTRAINT [PK_VoucherLoginUseCount] PRIMARY KEY ([ID]),
 CONSTRAINT [VoucherLoginUseCount$FK_VoucherLoginUseCount_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID])
)

END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'UX_VoucherLoginUseCount' AND object_id = OBJECT_ID('VoucherLoginUseCount'))
    BEGIN      
		CREATE NONCLUSTERED INDEX [UX_VoucherLoginUseCount] ON [dbo].[VoucherLoginUseCount] 
		(
			[VoucherID] ASC,
			[Username] ASC,
			[CompanyCode] ASC
		)
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherNotification]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[VoucherNotification](
  [ID] [uniqueidentifier]  NOT NULL,
  [VoucherID] int NOT NULL,
  [CompanyCode]  varchar(100) NOT NULL, 
  [Username]  varchar(100) NOT NULL, 
  [ExternalCode] varchar(100) NULL,
  [NotificationMessage] varchar(100) NULL,
  [NotificationStatusID] int NULL,
  [NotificationOnUtc] datetime NULL,
  [UserEmail] varchar(100) NULL,
  [CreatedOnUtc] datetime NOT NULL, 
  [CreatedBy] varchar(100)  NOT NULL, 
 CONSTRAINT [PK_VoucherNotification] PRIMARY KEY ([ID])
)

END
GO

IF NOT EXISTS (SELECT NULL FROM SYS.EXTENDED_PROPERTIES WHERE [major_id] = OBJECT_ID('VoucherNotification') AND [name] = N'MS_Description' AND [minor_id] = (SELECT [column_id] FROM SYS.COLUMNS WHERE [name] = 'NotificationStatusID' AND [object_id] = OBJECT_ID('VoucherNotification')))
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1=Success, 2=Warning, 3=Error' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'VoucherNotification', @level2type=N'COLUMN',@level2name=N'NotificationStatusID'
GO


IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherNotification_VoucherID' AND object_id = OBJECT_ID('VoucherNotification'))
    BEGIN      
      CREATE INDEX IX_VoucherNotification_VoucherID ON dbo.VoucherNotification (VoucherID)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherNotification_ExternalCode' AND object_id = OBJECT_ID('VoucherNotification'))
    BEGIN      
      CREATE INDEX IX_VoucherNotification_ExternalCode ON dbo.VoucherNotification (ExternalCode)
    END
GO

IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IX_VoucherNotification_CompanyCode_Username' AND object_id = OBJECT_ID('VoucherNotification'))
    BEGIN      
      CREATE INDEX IX_VoucherNotification_CompanyCode_Username ON dbo.VoucherNotification (CompanyCode, Username)
    END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VoucherHistory]') AND type in (N'U'))
	BEGIN

		CREATE TABLE [dbo].[VoucherHistory](
			[ID] [int] IDENTITY(1,1) NOT NULL,
			[VoucherID] [int] NOT NULL,
			[VoucherJSON] [varchar](max),
			[HistorizedOnUtc] [datetime] NOT NULL,
			[HistorizedBy] [varchar](100),
			CONSTRAINT [PK_VoucherHistory] PRIMARY KEY ([ID]),
			CONSTRAINT [VoucherHistory$FK_Voucher] FOREIGN KEY([VoucherID]) REFERENCES [dbo].[Voucher] ([ID])
		)

	END
GO

COMMIT
GO