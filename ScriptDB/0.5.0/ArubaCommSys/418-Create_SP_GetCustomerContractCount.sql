SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerContractCount')
    DROP PROCEDURE dbo.[GetCustomerContractCount]
GO


CREATE PROCEDURE [dbo].[GetCustomerContractCount]
	@CustomerCode varchar(64)
	
AS
BEGIN
	
	SET NOCOUNT ON;

    SELECT  count(o.[MainCategoryID])as noOfContracts
	,o.MainCategoryID
	,PC.Name
	,pc.ProductCategoryCode
	,pc.ProductCategoryID
	,pfc.ProductFamilyID
	,pfc.IsSecondary
	,pf.ProductFamilyCode

	FROM [dbo].COMM_Contracts o
	INNER JOIN COMM_ProductFamilyCategory PFC on o.MainCategoryID = pFc.[ProductCategoryID]
	INNER JOIN [dbo].[COMM_ProductCategories] PC on o.MainCategoryID = pc.ProductCategoryID 
	INNER JOIN [dbo].[COMM_ProductFamily] PF on PFC.ProductFamilyID = PF.ProductFamilyID
	inner join cust_subjects sub on sub.subjectid = o.CustomerSubjectID
	WHERE 
	sub.subjectcode=@CustomerCode
	
	
	GROUP BY o.[MainCategoryID]
	,PC.Name
	,pc.ProductCategoryCode
	,o.CustomerSubjectID
	, pc.ProductCategoryID
	,pfc.ProductFamilyID
	,pfc.IsSecondary
	,pf.ProductFamilyCode
END





GO
COMMIT
GO
