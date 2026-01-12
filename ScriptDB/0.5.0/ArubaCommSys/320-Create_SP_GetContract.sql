SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

use ArubaCommSys

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContract')
    DROP PROCEDURE dbo.[GetContract]
GO

CREATE PROCEDURE [dbo].[GetContract]	
	@ContractCode varchar(64)
AS
BEGIN
	SELECT
		CO.ContractID,
		CU.SubjectCode CustomerCode,
		CI.FirstName,
		CI.LastName,
		CI.BusinessName,
		CU.UserName,
		company.SubjectCode CompanyCode,
		BR.BrandCode BrandCode,
		BR.Name AS BrandName,
		CO.Description,
		CO.MainCategoryID,
		PC.ProductCategoryCode AS MainCategoryCode,
		CO.StatusID,
		CO.ActivatedOnUtc,
		CO.ExpiresOnUtc,
		CO.DeactivatedOnUtc,
		CO.ContractCode
	FROM
		[dbo].[COMM_Contracts] AS CO
		INNER JOIN [dbo].[CUST_Subjects] AS CU ON CO.CustomerSubjectID = CU.SubjectId
		INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CO.CustomerSubjectID = CI.SubjectID AND CI.SubjectIdentityTypeId = 1
		INNER JOIN [dbo].[COMM_Brands] AS BR ON CO.SupplierBrandID = BR.BrandID
		INNER JOIN [dbo].[COMM_ProductCategories] AS PC ON CO.MainCategoryID = PC.ProductCategoryID		
		INNER JOIN [dbo].[CUST_Subjects] AS company ON company.SubjectId = CO.SupplierSubjectID
	WHERE
		CO.ContractCode = @ContractCode
END




GO
COMMIT
GO
