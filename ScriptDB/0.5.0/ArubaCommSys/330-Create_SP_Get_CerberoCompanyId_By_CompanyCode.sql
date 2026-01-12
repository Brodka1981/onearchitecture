SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Get_CerberoCompanyId_By_CompanyCode')
    DROP PROCEDURE dbo.[Get_CerberoCompanyId_By_CompanyCode]
GO


CREATE PROCEDURE [dbo].[Get_CerberoCompanyId_By_CompanyCode]
	@companyCode varchar(100)
AS
BEGIN

	SELECT	CerberoCompanyId
	FROM	[CUST_SubjectsCompanyOptions] join [CUST_Subjects] 
	on [CUST_SubjectsCompanyOptions].SubjectCompanyId = [CUST_Subjects].SubjectId
	and [CUST_Subjects].SubjectTypeId = 2 and [CUST_Subjects].SubjectCode = @companyCode
	
END




GO
COMMIT
GO
