SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsCustomerExisting')
    DROP PROCEDURE dbo.[IsCustomerExisting]
GO


CREATE proc [dbo].[IsCustomerExisting] 
	(@CustomerTypeID int, 
	@BrandCode varchar(50), 
	@FiscalCode nvarchar(50), 
	@VATNumber nvarchar(50), 
	@isoCode varchar(4), 
	@CustomerCode varchar(64)) 
AS
	
	SELECT
	CASE @CustomerTypeID

	WHEN 1 THEN	
		(SELECT	COUNT(*) 
		FROM	CUST_SubjectIdentities ci
		JOIN	CUST_Subjects c ON c.SubjectId = ci.SubjectId
		JOIN	COMM_Brands brands on c.ParentSubjectBrandId = brands.BrandId
		JOIN	CUST_SubjectsStatus cs ON cs.StatusId = c.StatusId
		JOIN	CUST_Countries co ON ci.CountryID = co.CountryID
		WHERE	cs.StatusId <> 99
			AND	c.SubjectTypeId = @CustomerTypeID
			AND (@CustomerCode IS NULL OR (c.subjectCode <> @CustomerCode))
			AND brands.BrandCode = @BrandCode
			AND ci.SubjectIdentityTypeId = 1
			AND ci.VatNumber1 IS NULL
			AND ci.VatNumber2 IS NULL
			AND ci.FiscalCode = @FiscalCode)	
	WHEN 2 THEN
		(SELECT	COUNT(*)
		 FROM	CUST_SubjectIdentities ci
		 JOIN	CUST_Subjects c ON c.SubjectId = ci.SubjectId
		 JOIN	CUST_SubjectsStatus cs ON cs.StatusId = c.StatusId
		 JOIN	CUST_Countries co ON ci.CountryID = co.CountryID
		 JOIN	COMM_Brands brands on c.ParentSubjectBrandId = brands.BrandId
		 WHERE	cs.StatusId <> 99
			AND c.SubjectTypeId = @CustomerTypeID
			AND (@CustomerCode IS NULL OR (c.subjectCode <> @CustomerCode))
			AND brands.BrandCode = @BrandCode
			AND ci.SubjectIdentityTypeId = 1
			AND (ci.VatNumber1 = @VATNumber OR ci.VatNumber2 = @VATNumber))
	WHEN 3 THEN
		(SELECT	COUNT(*)
		 FROM	CUST_SubjectIdentities ci
		 JOIN	CUST_Subjects c ON c.SubjectId = ci.SubjectId
		 JOIN	CUST_SubjectsStatus cs ON cs.StatusId = c.StatusId
		 JOIN	CUST_Countries co ON ci.CountryID = co.CountryID
		 JOIN	COMM_Brands brands on c.ParentSubjectBrandId = brands.BrandId
		 WHERE	cs.StatusId <> 99
			AND c.SubjectTypeId = @CustomerTypeID
			AND (@CustomerCode IS NULL OR (c.subjectCode <> @CustomerCode))
			AND brands.BrandCode = @BrandCode
			AND ci.SubjectIdentityTypeId = 1
			AND (ci.VatNumber1 = @VATNumber OR ci.VatNumber2 = @VATNumber))
	WHEN 4 THEN
		(SELECT	COUNT(*)
		 FROM	CUST_SubjectIdentities ci
		 JOIN	CUST_Subjects c ON c.SubjectId = ci.SubjectId
		 JOIN	CUST_SubjectsStatus cs ON cs.StatusId = c.StatusId
		 JOIN	CUST_Countries co ON ci.CountryID = co.CountryID
		 JOIN	COMM_Brands brands on c.ParentSubjectBrandId = brands.BrandId
		 WHERE cs.StatusId <> 99
			AND c.SubjectTypeId = @CustomerTypeID
			AND (@CustomerCode IS NULL OR (c.subjectCode <> @CustomerCode))
			AND brands.BrandCode = @BrandCode
			AND ci.SubjectIdentityTypeId = 1
			AND (ci.VatNumber1 = @VATNumber OR ci.VatNumber2 = @VATNumber))
	ELSE
	1
	END





GO
COMMIT
GO
