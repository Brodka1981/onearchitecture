SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerIDByLoginByBrand')
    DROP PROCEDURE dbo.[GetCustomerIDByLoginByBrand]
GO

CREATE PROCEDURE [dbo].[GetCustomerIDByLoginByBrand]
	@Username VARCHAR(50),
	@CompanyID int,
	@BrandID int
as
Begin
	
    IF (@CompanyID is not null AND @BrandID is not null)
    BEGIN
	
		SELECT	SubjectID CustomerID
		FROM	CUST_Subjects
		WHERE	ParentSubjectId = @CompanyID
		AND	ParentSubjectBrandId = @BrandID
		AND	UserName = @UserName 
		AND	StatusId = 1
     
     END
end




GO
COMMIT
GO
