SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanyIDByCode')
    DROP PROCEDURE dbo.[GetCompanyIDByCode]
GO

CREATE PROCEDURE GetCompanyIDByCode
	@CompanyCode varchar(64)
AS
BEGIN
	SELECT	SubjectId
	FROM	CUST_Subjects
	WHERE	SubjectCode = @CompanyCode
	
END



GO
COMMIT
GO
