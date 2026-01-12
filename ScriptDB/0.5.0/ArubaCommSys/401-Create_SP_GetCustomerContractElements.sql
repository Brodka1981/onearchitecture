SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerContractElements')
    DROP PROCEDURE dbo.[GetCustomerContractElements]
GO


CREATE PROCEDURE [dbo].[GetCustomerContractElements] 
	
	@CustomerCode varchar(64) ,
	@MainCategoryID as int
AS
BEGIN
	
	SET NOCOUNT ON;
	
	SELECT 
	CE.[ProductID]
	,COUNT(CE.productID) as ContractElementCount	
	,P.[ProductCode]
	,P.[Name]
	
	FROM [dbo].[COMM_ContractElements] CE
	
	INNER JOIN [dbo].[COMM_Contracts] C on C.ContractID = CE.ContractID
	INNER JOIN [dbo].[COMM_Products] P on P.ProductID = CE.ProductID
	INNER JOIN [dbo].[COMM_ProductCategories] PC on pc.ProductCategoryID = P.[ProductCategoryID]
	inner join CUST_Subjects sub on sub.subjectid=C.CustomerSubjectID
	
	WHERE sub.subjectcode = @CustomerCode
	  AND C.MainCategoryID = @MainCategoryID

	GROUP BY CE.productID	
	,P.[ProductCode]
	,P.[Name]


END





GO
COMMIT
GO
