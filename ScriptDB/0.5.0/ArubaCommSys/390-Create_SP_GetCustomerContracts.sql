SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerContracts')
    DROP PROCEDURE dbo.[GetCustomerContracts]
GO


CREATE PROCEDURE [dbo].[GetCustomerContracts] 
	
	@CustomerCode varchar(64) 
AS
BEGIN
	
	SET NOCOUNT ON;
	 	
	SELECT [CustomerSubjectID] CustomerID
	   ,[SupplierSubjectID] CompanyID
	   ,[SupplierBrandID] BrandID
	   ,[Description]
	   ,[MainCategoryID]
	   ,[COMM_Contracts].[StatusID]
	   ,[ActivatedOnUtc]
	   ,[ExpiresOnUtc]
	   ,[DeactivatedOnUtc]
	   ,[ContractCode]
	  FROM [dbo].[COMM_Contracts] 
	  inner join CUST_Subjects on [COMM_Contracts].[CustomerSubjectID] = CUST_Subjects.subjectid
	 WHERE SubjectCode = @CustomerCode

END





GO
COMMIT
GO
