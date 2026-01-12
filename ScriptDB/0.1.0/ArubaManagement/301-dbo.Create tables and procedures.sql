SET XACT_ABORT ON
BEGIN TRAN
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SYST_Languages]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[SYST_Languages](
	[LanguageID] [int] NOT NULL,
	[IsoCode] [varchar](8) NOT NULL,
	[Name] [varchar](64) NOT NULL,
 CONSTRAINT [PK_SYST_Languages] PRIMARY KEY CLUSTERED 
(
	[LanguageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UQ_SYST_Languages] UNIQUE NONCLUSTERED 
(
	[IsoCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO



IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_WorkflowContracts]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_WorkflowContracts](
	[WorkflowContractID] [int] IDENTITY(1,1) NOT NULL,
	[WorkflowID] [varchar](64) NOT NULL,
	[StepID] [int] NULL,
	[RelativeIndex] [int] NOT NULL,
	[IsMandatory] [bit] NOT NULL,
	[IsPreselected] [bit] NULL,
	[IsLinkOnly] [bit] NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
    [AvailableOptions] [int] NOT NULL,
 CONSTRAINT [PK_LEGL_WorkflowContracts] PRIMARY KEY CLUSTERED 
(
	[WorkflowContractID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_ProductContracts]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_ProductContracts](
	[ProductContractID] [int] IDENTITY(1,1) NOT NULL,
	[ProductFamilyID] [int] NULL,
	[ProductID] [int] NULL,
	[ArticleID] [int] NULL,
	[RelativeIndex] [int] NOT NULL,
	[IsMandatory] [bit] NOT NULL,
	[IsPreselected] [bit] NULL,
	[IsLinkOnly] [bit] NOT NULL,
	[CratedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
    [AvailableOptions] [int] NOT NULL,
 CONSTRAINT [PK_LEGL_ProductContracts] PRIMARY KEY CLUSTERED 
(
	[ProductContractID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_ContractSignatures]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_ContractSignatures](
	[ContractSignatureID] [int] IDENTITY(1,1) NOT NULL,
	[ContractCode] [varchar](32) NOT NULL,
	[CompanyID] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[CustomerID] [int] NOT NULL,
	[SignedOnUtc] [datetime] NOT NULL,
	[IsSigned] [bit] NOT NULL,
	[SignatureIPAddress] [varchar](48) NOT NULL,
	[SignatureContent] [nvarchar](256) NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
	[WorkflowID] [varchar](64) NULL,
	[StepID] [int] NULL,
	[ProductFamilyID] [int] NULL,
	[ProductID] [int] NULL,
	[ArticleID] [int] NULL,
	[OrderID] [int] NULL,
 CONSTRAINT [PK_LEGL_ContractSignatures] PRIMARY KEY CLUSTERED 
(
	[ContractSignatureID] ASC,
	[ContractCode] ASC,
	[CompanyID] ASC,
	[Version] ASC,
	[CustomerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_Contracts]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_Contracts](
	[ContractCode] [varchar](32) NOT NULL,
	[CompanyID] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[CreatedOnUtc] [datetime] NOT NULL,
	[CreatedBy] [varchar](64) NOT NULL,
	[ModifiedOnUtc] [datetime] NULL,
	[ModifiedBy] [varchar](64) NULL,
 CONSTRAINT [PK_LEGL_Contracts] PRIMARY KEY CLUSTERED 
(
	[ContractCode] ASC,
	[CompanyID] ASC,
	[Version] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_ContractContents]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_ContractContents](
	[ContractCode] [varchar](32) NOT NULL,
	[CompanyID] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[LanguageID] [int] NOT NULL,
	[Text] [nvarchar](max) NOT NULL,
	[DownloadUrl] [nvarchar](128) NOT NULL,
 CONSTRAINT [PK_LEGL_ContractContents_1] PRIMARY KEY CLUSTERED 
(
	[ContractCode] ASC,
	[CompanyID] ASC,
	[Version] ASC,
	[LanguageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_ProductContractRelations]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_ProductContractRelations](
	[ContractCode] [varchar](32) NOT NULL,
	[CompanyID] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[ProductContractID] [int] NOT NULL,
 CONSTRAINT [PK_LEGL_ProductContractRelations] PRIMARY KEY CLUSTERED 
(
	[ContractCode] ASC,
	[CompanyID] ASC,
	[Version] ASC,
	[ProductContractID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LEGL_WorkflowContractRelations]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[LEGL_WorkflowContractRelations](
	[ContractCode] [varchar](32) NOT NULL,
	[CompanyID] [int] NOT NULL,
	[Version] [int] NOT NULL,
	[WorkflowContractID] [int] NOT NULL,
 CONSTRAINT [PK_LEGL_WorkflowContractRelations] PRIMARY KEY CLUSTERED 
(
	[ContractCode] ASC,
	[CompanyID] ASC,
	[Version] ASC,
	[WorkflowContractID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Provinces]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[CUST_Provinces](
	[ProvinceID] [int] IDENTITY(1,1) NOT NULL,
	[CountryID] [int] NOT NULL,
	[Code] [varchar](64) NOT NULL,
	[NameEnglish] [varchar](512) NOT NULL,
 CONSTRAINT [PK_SYST_Provinces] PRIMARY KEY CLUSTERED 
(
	[ProvinceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Countries]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[CUST_Countries](
	[CountryID] [int] IDENTITY(1,1) NOT NULL,
	[IsoCode] [varchar](4) NOT NULL,
	[PhonePrefix] [varchar](8) NULL,
	[NameEnglish] [varchar](512) NOT NULL,
 CONSTRAINT [PK_SYST_Countries_1] PRIMARY KEY CLUSTERED 
(
	[CountryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END
GO



IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CUST_Cities]') AND type in (N'U'))
BEGIN

CREATE TABLE [dbo].[CUST_Cities](
	[CityID] [int] IDENTITY(1,1) NOT NULL,
	[ProvinceID] [int] NULL,
	[CountryID] [int] NULL,
	[Code] [varchar](64) NOT NULL,
	[NameEnglish] [varchar](512) NOT NULL,
 CONSTRAINT [PK_SYST_Cities] PRIMARY KEY CLUSTERED 
(
	[CityID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END




IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[vLatestContracts]') AND type in (N'V'))
BEGIN

DROP VIEW [dbo].[vLatestContracts]

END
GO

create view [dbo].[vLatestContracts]
as
select contr.ContractCode, contr.CompanyID, contr.Version, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy
From [dbo].[LEGL_Contracts] contr,  (select ContractCode, CompanyID, MAX(Version) as Version
from [dbo].[LEGL_Contracts]
Group by ContractCode, CompanyID
) as tab

where contr.ContractCode = tab.ContractCode and contr.CompanyID = tab.CompanyId and contr.Version = tab.Version 
GO




IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCities')
EXEC('CREATE PROCEDURE dbo.GetCities as set nocount on;')
GO

alter procedure [dbo].[GetCities]
@IsoCodes nvarchar(2000)
As
Begin

Declare @selectAll int
Set @selectAll = 0

if @IsoCodes is null or @IsoCodes = ''
Begin
	Set @selectAll = 1
end

Select CityID,c.[ProvinceID], ISNULL(c.CountryID,p.CountryID) as CountryID, c.[Code], c.[NameEnglish]
from [dbo].[CUST_Cities] as c left join
[dbo].[CUST_Provinces] as p on c.ProvinceID = p.ProvinceID
where 

ISNULL(c.CountryID,p.CountryID)  in 
(
Select CountryID
From [dbo].[CUST_Countries]
Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
)
End
GO



IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractSignatures')
EXEC('CREATE PROCEDURE dbo.GetContractSignatures as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetContractSignatures]
@CustomerID INT
AS
BEGIN
SELECT * FROM [dbo].[LEGL_ContractSignatures]
WHERE [CustomerID] = @CustomerID
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractSignature')
EXEC('CREATE PROCEDURE dbo.GetContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetContractSignature]
@ContractSignatureID int,
@ContractCode varchar(32),
@CompanyID int,
@Version int,
@CustomerID int
AS
BEGIN
SELECT * FROM [dbo].[LEGL_ContractSignatures]
WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
	AND [Version] = @Version AND [CustomerID] = @CustomerID
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLatestContractSignature')
EXEC('CREATE PROCEDURE dbo.GetLatestContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[GetLatestContractSignature]
@ContractCode VARCHAR(32),
@SignatureContent NVARCHAR(256),
@CustomerID INT = null
AS
BEGIN
SELECT TOP 1 * FROM [dbo].[LEGL_ContractSignatures]
WHERE (@CustomerID is null or [CustomerID] = @CustomerID)
AND [ContractCode] = @ContractCode
AND [SignatureContent] = @SignatureContent
ORDER BY COALESCE([ModifiedOnUtc], [CreatedOnUtc]) DESC
END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCountries')
EXEC('CREATE PROCEDURE dbo.GetCountries as set nocount on;')
GO

alter procedure [dbo].[GetCountries]
@IsoCodes nvarchar(2000)
As
Begin

IF @IsoCodes IS NULL OR @IsoCodes = ''
BEGIN
	SELECT CountryID, IsoCode, PhonePrefix, NameEnglish
	FROM [dbo].[CUST_Countries]
END
ELSE BEGIN
	SELECT CountryID, IsoCode, PhonePrefix, NameEnglish
	FROM [dbo].[CUST_Countries]
	WHERE CHARINDEX(IsoCode, @IsoCodes) > 0
END
end
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegacyByFlowAndStep')
EXEC('CREATE PROCEDURE dbo.[GetLegacyByFlowAndStep] as set nocount on;')
GO

alter Procedure [dbo].[GetLegacyByFlowAndStep]
@StepID int = null,
@WorkflowID varchar(64),
@CompanyID int
as
Begin


select legContracts.CompanyID, legContracts.ContractCode,workflowContract.IsMandatory, workflowContract.IsPreselected,workflowContract.RelativeIndex,workflowContract.IsLinkOnly,
contractRelation.Version,workflowContract.AvailableOptions
from vLatestContracts legContracts inner join 
[dbo].[LEGL_WorkflowContractRelations] contractRelation on 
						legContracts.ContractCode = contractRelation.ContractCode and 
						legContracts.CompanyID = contractRelation.CompanyID and 
						legContracts.Version = contractRelation.Version  inner join
[dbo].[LEGL_WorkflowContracts] workflowContract on workflowContract.WorkflowContractID = contractRelation.WorkflowContractID
Where legContracts.CompanyID = @CompanyID and workflowContract.WorkflowID = @WorkflowID and 
 ((@StepID IS NULL and workflowContract.StepID is null) OR workflowContract.StepID = @StepID) 




END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegacyByProductFamily')
EXEC('CREATE PROCEDURE dbo.[GetLegacyByProductFamily] as set nocount on;')
GO

alter Procedure [dbo].[GetLegacyByProductFamily]
@ProductFamilyID int,
@ProductID int = null,
@ArticleID int = null
As
Begin


select 
	c.ContractCode, 
	c.CompanyID, 
	c.Version, 
	p.IsMandatory, 
	p.IsPreselected,
	p.RelativeIndex,
	p.IsLinkOnly,
    p.AvailableOptions
from [dbo].vLatestContracts as c inner join
	 [dbo].[LEGL_ProductContractRelations] as r on (c.ContractCode = r.ContractCode and c.CompanyID = r.CompanyID and c.Version = r.Version)
	 inner join [dbo].[LEGL_ProductContracts] as p on p.ProductContractID = r.ProductContractID	 
where 
	p.ProductFamilyID = @ProductFamilyID and
	((@ProductID IS NULL and p.ProductID is null) OR p.ProductID = @ProductID) and 
	((@ArticleID IS NULL and p.ArticleID is null) OR p.ArticleID = @ArticleID) 


End
GO




IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvinces')
EXEC('CREATE PROCEDURE dbo.GetProvinces as set nocount on;')
GO

alter procedure [dbo].[GetProvinces]
@IsoCodes nvarchar(2000)
As
Begin

Declare @selectAll int
Set @selectAll = 0

if @IsoCodes is null or @IsoCodes = ''
Begin
	Set @selectAll = 1
end

Select * from [dbo].[CUST_Provinces]
where CountryID in (
Select CountryID
From [dbo].[CUST_Countries]
Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
)

End
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractSignature')
EXEC('CREATE PROCEDURE dbo.InsertContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[InsertContractSignature]
@ContractCode varchar(32),
@CompanyID int,
@Version int, 
@CustomerID int,
@SignedOnUtc datetime,
@IsSigned bit,
@SignatureIPAddress nvarchar(48),
@SignatureContent nvarchar(256),
@CreatedOnUtc datetime,
@CreatedBy varchar(64),
@WorkflowID varchar(64),
@StepID int,
@ProductFamilyID int,
@ProductID int,
@ArticleID int,
@OrderID int,
@ContractSignatureID int OUTPUT
AS
BEGIN

INSERT INTO [dbo].[LEGL_ContractSignatures]
           ([ContractCode]
           ,[CompanyID]
           ,[Version]
		   ,[CustomerID]
           ,[SignedOnUtc]
           ,[IsSigned]
           ,[SignatureIPAddress]
           ,[SignatureContent]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[WorkflowID]
           ,[StepID]
           ,[ProductFamilyID]
           ,[ProductID]
           ,[ArticleID]
           ,[OrderID])
     VALUES (@ContractCode,@CompanyID,@Version,@CustomerID,@SignedOnUtc,@IsSigned,@SignatureIPAddress,@SignatureContent,
	 @CreatedOnUtc, @CreatedBy, @WorkflowID, @StepID, @ProductFamilyID, @ProductID, @ArticleID, @OrderID)

SELECT @ContractSignatureID = @@IDENTITY

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateContractSignature')
EXEC('CREATE PROCEDURE dbo.UpdateContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[UpdateContractSignature]
@ContractSignatureID int,
@ContractCode varchar(32),
@CompanyID int,
@Version int,
@CustomerID int,
@SignedOnUtc datetime,
@IsSigned bit,
@SignatureIPAddress nvarchar(48),
@SignatureContent nvarchar(256),
@ModifiedOnUtc datetime,
@ModifiedBy varchar(64),
@WorkflowID varchar(64),
@StepID int,
@ProductFamilyID int,
@ProductID int,
@ArticleID int,
@OrderID int
AS
BEGIN

UPDATE [dbo].[LEGL_ContractSignatures]
SET   [SignedOnUtc] = @SignedOnUtc, [IsSigned] = @IsSigned, 
      [SignatureIPAddress] = @SignatureIPAddress, [SignatureContent] = @SignatureContent,
	  [ModifiedOnUtc] = @ModifiedOnUtc, [ModifiedBy] = @ModifiedBy, [WorkflowID] = @WorkflowID,
	  [StepID] = @StepID, [ProductFamilyID] = @ProductFamilyID, [ProductID] = @ProductID, [ArticleID] = @ArticleID, [OrderID] = @OrderID
WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
AND [Version] = @Version AND [CustomerID] = @CustomerID

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteContractSignature')
EXEC('CREATE PROCEDURE dbo.DeleteContractSignature as set nocount on;')
GO

ALTER PROCEDURE [dbo].[DeleteContractSignature]
@ContractSignatureID int,
@ContractCode varchar(32),
@CompanyID int,
@Version int,
@CustomerID int
AS
BEGIN

DELETE FROM [dbo].[LEGL_ContractSignatures]
WHERE [ContractSignatureID] = @ContractSignatureID AND [ContractCode] = @ContractCode AND [CompanyID] = @CompanyID
AND [Version] = @Version AND [CustomerID] = @CustomerID

END
GO


IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractContents')
EXEC('CREATE PROCEDURE dbo.GetContractContents as set nocount on;')
GO

alter Procedure [dbo].[GetContractContents]
@ContractCode nvarchar(32),
@CompanyID int,
@Version int
As
Begin

select LanguageID, Text, DownloadUrl 
from [dbo].[LEGL_ContractContents] 
where ContractCode=@ContractCode and CompanyID=@CompanyId and Version=@Version

End
GO



IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPhonePrefixes')
EXEC('CREATE PROCEDURE dbo.GetPhonePrefixes as set nocount on;')
GO

ALTER procedure [dbo].[GetPhonePrefixes]
As
Begin

SELECT [PhonePrefix]	  
  FROM [ArubaManagement].[dbo].[CUST_Countries]
  order by LEN(PhonePrefix) desc

END
GO




COMMIT
GO