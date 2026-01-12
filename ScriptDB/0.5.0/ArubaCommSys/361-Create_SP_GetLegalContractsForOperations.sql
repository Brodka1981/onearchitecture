SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLegalContractsForOperations')
    DROP PROCEDURE dbo.[GetLegalContractsForOperations]
GO

CREATE Procedure [dbo].[GetLegalContractsForOperations]
	@CompanyCode varchar(64),
	@Operations varchar(255)
as
Begin

	select contract.ContractID,
	       contract.ContractCode,
	       company.SubjectCode CompanyCode,	
	       content.Version,
	       operation.RelativeIndex,
	       operation.IsMandatory,
	       operation.IsPreselected,
	       operation.IsLinkOnly,
	       operation.AvailableOptions, 
	       operation.OperationContractID,
	       content.ContractID Cont_ContractID,     
	       content.Language Cont_Language,
	       content.Text Cont_Text,
	       content.DownloadUrl Cont_DownloadUrl      	
	  from LEGL_Contracts contract
	       inner join LEGL_OperationContracts operation on operation.ContractID=contract.ContractID
	       inner join LEGL_ContractContents content on content.ContractID=contract.ContractID
	       inner join CUST_Subjects company on company.SubjectId=contract.CompanyID
	       inner join (select ContractID,max(Version) version
			     from LEGL_ContractContents
			    group by ContractID) maxVersion 
			   on content.ContractID=maxVersion.ContractID 
			  and content.Version=maxVersion.version
	 where company.SubjectCode=@CompanyCode
	   and (@Operations is null or operation.ServiceName + '.' + operation.OperationName in (Select ID From fnSplitter(@Operations,',')))
END


GO
COMMIT
GO
