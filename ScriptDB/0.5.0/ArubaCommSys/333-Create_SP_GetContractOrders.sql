SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractOrders')
    DROP PROCEDURE dbo.[GetContractOrders]
GO


CREATE PROCEDURE [dbo].[GetContractOrders]
	@ContractCode varchar(64)
AS
BEGIN
	SELECT 		
		O.OrderCode,
		C.SubjectCode CustomerCode,
		C.[UserName],
		CI.[FirstName],
		CI.[LastName],
		CI.[BusinessName],
		company.SubjectCode [CompanyCode],
		B.BrandCode,
		B.[Name] AS BrandName,
		O.[StatusID],
		O.[BillingStatusID],
		O.[TotalPriceBeforeVat],
		O.[TotalPriceWithVat],
		CAST(0 AS DECIMAL(18,2)) AS PaymentPrice,
		O.[CreatedOnUtc],
		CAST(null AS DATETIME) AS PaidOnUtc,
		O.[ProcessedOnUct],
		PC.[ProductCategoryCode] AS MainCategoryCode,
		O.[Description],
		CUR.[CurrencyCode]
	FROM	
		[dbo].[COMM_ContractsOrders] AS CO
		INNER JOIN [dbo].COMM_Contracts Contract on Contract.ContractID = CO.ContractID
		INNER JOIN [dbo].[COMM_Orders] AS O ON O.[OrderID] = CO.[OrderID]
		INNER JOIN [dbo].[COMM_Brands] AS B ON O.[SellerBrandID] = B.[BrandID]
		INNER JOIN [dbo].[CUST_Subjects] AS C ON C.[SubjectId] = O.PurchaserSubjectID 	
		INNER JOIN [dbo].[CUST_Subjects] AS company ON company.[SubjectId] = O.SellerSubjectID 	
  		INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CI.[SubjectId] = C.[SubjectID] AND CI.[SubjectIdentityTypeId] = 1
		LEFT JOIN [dbo].[COMM_ProductCategories] AS PC ON PC.[ProductCategoryID] = O.[MainCategoryID]
		LEFT JOIN [dbo].[COMM_Currencies] AS CUR ON O.CurrencyID = CUR.CurrencyID
	WHERE
		Contract.[ContractCode] = @ContractCode
END





GO
COMMIT
GO
