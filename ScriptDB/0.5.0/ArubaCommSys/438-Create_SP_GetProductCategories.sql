SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductCategories')
    DROP PROCEDURE dbo.[GetProductCategories]
GO

CREATE PROCEDURE [dbo].[GetProductCategories]
	@CompanyCode varchar(64) = null
AS
BEGIN

	 
	declare @CompanyID as int
	select @CompanyID=max(SubjectID)
	  from CUST_Subjects 
	 where SubjectCode=@CompanyCode
	   and SubjectTypeId in (1,2)


	SELECT
		ProductCategoryID,
		ProductCategoryCode,
		Name,
		COMM_ProductCategories.SellerSubjectID CompanyID
	FROM dbo.COMM_ProductCategories
	where (@CompanyID is null or COMM_ProductCategories.SellerSubjectID = @CompanyID)

END




GO
COMMIT
GO
