SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegalContractsForProducts')
    DROP PROCEDURE dbo.[GetLegalContractsForProducts]
GO

CREATE Procedure [dbo].[GetLegalContractsForProducts]
	@CompanyCode varchar(64),
	@ProductCodes varchar(255)
as
Begin

	select contract.ContractID,
	       contract.ContractCode,
	       company.SubjectCode CompanyCode,	
	       content.Version,
	       productContracts.RelativeIndex,
	       productContracts.IsMandatory,
	       productContracts.IsPreselected,
	       productContracts.IsLinkOnly,
	       productContracts.AvailableOptions, 
	       productContracts.ProductContractID,
	       content.ContractID Cont_ContractID, 
	       content.ContractContentID Cont_ContractContentID,   
	       content.Language Cont_Language,
	       content.Text Cont_Text,
	       content.DownloadUrl Cont_DownloadUrl  	           	
	  from LEGL_Contracts contract
	       inner join LEGL_ProductContracts productContracts 
			on productContracts.ContractID=contract.ContractID			
	       left join COMM_Products products 
			on productContracts.ProductID = products.ProductID 			
	       inner join LEGL_ContractContents content on content.ContractID=contract.ContractID
	       inner join CUST_Subjects company on company.SubjectId=contract.CompanyID
	       inner join (select ContractID,max(Version) version
			     from LEGL_ContractContents
			    group by ContractID) maxVersion 
			   on content.ContractID=maxVersion.ContractID 
			  and content.Version=maxVersion.version	 
	 where company.SubjectCode=@CompanyCode	   
	   and (products.ProductCode in (Select ID From fnSplitter(@ProductCodes,','))
	        or productContracts.ProductCategoryID in (select ProductCategoryID from GetAllSupCategoriesTreeFromProductList(@ProductCodes)))

END


GO
COMMIT
GO
