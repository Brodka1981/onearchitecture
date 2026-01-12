SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyAndBrandMatching')
    DROP PROCEDURE dbo.[GetCompanyAndBrandMatching]
GO

CREATE PROCEDURE [dbo].[GetCompanyAndBrandMatching]
	@CompanyCode varchar(64),
	@BrandCode varchar(50),
	@IsMatching BIT OUTPUT
AS
BEGIN
	IF EXISTS(SELECT * 
		    FROM [dbo].[COMM_Brands] b
		         inner join CUST_Subjects company on company.SubjectId=b.OwnerSubjectID
		   WHERE BrandCode = @BrandCode 
		     AND company.SubjectCode = @CompanyCode) 
		SET @IsMatching = 1 
	ELSE SET @IsMatching = 0
END




GO
COMMIT
GO
