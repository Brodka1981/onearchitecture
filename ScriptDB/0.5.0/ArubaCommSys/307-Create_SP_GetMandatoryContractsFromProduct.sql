SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetMandatoryContractsFromProduct')
    DROP PROCEDURE dbo.[GetMandatoryContractsFromProduct]
GO

CREATE PROCEDURE [dbo].[GetMandatoryContractsFromProduct]
	@ProductID int
AS
	BEGIN
	
		SELECT CUST_Subjects.SubjectCode CompanyCode, LEGL_Contracts.ContractCode
		FROM LEGL_Contracts
		inner join LEGL_ProductContracts
			on LEGL_ProductContracts.ContractID = LEGL_Contracts.ContractID
		inner join CUST_Subjects 
			on CUST_Subjects.SubjectId=LEGL_Contracts.CompanyID and CUST_Subjects.SubjectTypeId=2
		where LEGL_ProductContracts.ProductID = @ProductID and LEGL_ProductContracts.IsMandatory = 1

	END

GO
COMMIT
GO
