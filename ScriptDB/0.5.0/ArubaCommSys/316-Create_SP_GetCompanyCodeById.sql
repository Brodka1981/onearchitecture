SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyCodeById')
    DROP PROCEDURE dbo.[GetCompanyCodeById]
GO

CREATE PROCEDURE GetCompanyCodeById
	@CompanyId int
AS
BEGIN
	SELECT	SubjectCode
	FROM	CUST_Subjects
	WHERE	SubjectId = @CompanyId
	
END



GO
COMMIT
GO
