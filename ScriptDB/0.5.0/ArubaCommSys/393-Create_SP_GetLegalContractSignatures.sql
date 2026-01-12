SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegalContractSignatures')
    DROP PROCEDURE dbo.[GetLegalContractSignatures]
GO

CREATE Procedure [dbo].[GetLegalContractSignatures]
	@CompanyCode varchar(64),
	@SignatureEmail varchar(255)
as
Begin

	SELECT customer.SubjectCode CustomerCode,
	       contractSignatures.SignedOnUtc,
	       contractSignatures.IsSigned,
	       contractSignatures.SignatureIPAddress,
	       contractSignatures.SignatureEmail,
	       contractSignatures.SignatureName,
	       products.ProductCode,
	       productCategories.ProductCategoryCode,
	       orders.OrderCode,
	       contracts.ContractCode,
	       content.ContractContentID cont_ContractContentID,
	       content.DownloadUrl cont_DownloadUrl,
	       content.Language cont_Language,
	       content.Text cont_Text	   
	  FROM [LEGL_ContractSignatures] contractSignatures
	       inner join LEGL_ContractSignatureRelations contractSignatureRelations 
		   on contractSignatureRelations.ContractSignatureID=contractSignatures.ContractSignatureID
	       inner join LEGL_Contracts contracts on contracts.ContractID=contractSignatures.ContractID
	       inner join CUST_Subjects customer on contractSignatures.SubjectID=customer.SubjectId	       
	       inner join CUST_Subjects company on company.SubjectId=contracts.CompanyID
	       left join COMM_Orders orders on orders.OrderID=contractSignatures.OrderID
	       
	       left join LEGL_ProductContracts productContracts 
		   on productContracts.ContractID=contracts.ContractID and
		      productContracts.ProductContractID=contractSignatureRelations.ProductContractID
	       left join COMM_Products products on products.ProductID=productContracts.ProductID	
	       left join COMM_ProductCategories productCategories 
		   on productCategories.ProductCategoryID=productContracts.ProductCategoryID
		
	       left join LEGL_OperationContracts operationContracts
	           on operationContracts.ContractID=contracts.ContractID and
	              operationContracts.OperationContractID=contractSignatureRelations.OperationContractID
	              
	       inner join LEGL_ContractContents content on content.ContractID=contracts.ContractID       
	       inner join (select ContractID,max(Version) version
			     from LEGL_ContractContents
			    group by ContractID) maxVersion 
			   on content.ContractID=maxVersion.ContractID 
			  and content.Version=maxVersion.version	 
	 where company.SubjectCode=@CompanyCode
	   and contractSignatures.SignatureEmail=@SignatureEmail
END



GO
COMMIT
GO
