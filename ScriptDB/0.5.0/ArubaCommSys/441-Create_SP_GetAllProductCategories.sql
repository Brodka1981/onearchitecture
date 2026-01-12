SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProductCategories')
    DROP PROCEDURE dbo.[GetAllProductCategories]
GO

CREATE PROCEDURE [dbo].[GetAllProductCategories]
AS
BEGIN
	SELECT
		ProductCategoryID,
		UPPER(ProductCategoryCode) AS ProductCategoryCode,
		Name AS ProductCategoryName,
		ParentCategoryID,
		UPPER(s.SubjectCode) AS CompanyCode
	FROM
		dbo.COMM_ProductCategories
		inner join CUST_Subjects s on s.SubjectId=COMM_ProductCategories.SellerSubjectID and s.SubjectTypeId=2
END




GO
COMMIT
GO
