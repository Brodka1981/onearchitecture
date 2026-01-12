USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetLegalContractsByContractCodes')
    DROP PROCEDURE [dbo].[GetLegalContractsByContractCodes]
GO

CREATE PROCEDURE [dbo].[GetLegalContractsByContractCodes]
(
    @CompanyCode varchar(64),
	@ContractCodes varchar(255)
)
AS
BEGIN

	SELECT contract.ContractID,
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
	  FROM LEGL_Contracts contract
	       INNER JOIN LEGL_ProductContracts productContracts 
			ON productContracts.ContractID=contract.ContractID			
	       LEFT JOIN COMM_Products products 
			ON productContracts.ProductID = products.ProductID 			
	       INNER JOIN LEGL_ContractContents content on content.ContractID=contract.ContractID
	       INNER JOIN CUST_Subjects company ON company.SubjectId=contract.CompanyID
	       INNER JOIN (SELECT ContractID,max(Version) version
			     FROM LEGL_ContractContents
			    GROUP BY ContractID) maxVersion 
			   ON content.ContractID=maxVersion.ContractID 
			  AND content.Version=maxVersion.version	 
	 where company.SubjectCode=@CompanyCode	   
	   AND (@ContractCodes is null OR contract.ContractCode IN (SELECT ID FROM fnSplitter(@ContractCodes,',')))	        
	   AND contract.Disabled=0
	 ORDER BY productContracts.RelativeIndex ASC

END
