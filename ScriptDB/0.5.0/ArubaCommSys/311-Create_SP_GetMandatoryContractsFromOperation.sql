SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetMandatoryContractsFromOperation')
    DROP PROCEDURE dbo.[GetMandatoryContractsFromOperation]
GO

CREATE PROCEDURE [dbo].[GetMandatoryContractsFromOperation]
	@ServiceName varchar(255),
	@OperationName varchar(255)
AS
	BEGIN
	
		SELECT 
		CUST_Subjects.SubjectCode CompanyCode, 
		LEGL_Contracts.ContractCode
		FROM LEGL_Contracts
		inner join LEGL_OperationContracts
		on LEGL_OperationContracts.ContractID = LEGL_Contracts.ContractID
		inner join CUST_Subjects 
			on CUST_Subjects.SubjectId=LEGL_Contracts.CompanyID and CUST_Subjects.SubjectTypeId=2
		where 
		LEGL_OperationContracts.ServiceName = @ServiceName and
		LEGL_OperationContracts.OperationName = @OperationName and
		LEGL_OperationContracts.IsMandatory = 1

	END


GO
COMMIT
GO
