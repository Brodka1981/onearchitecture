SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCompanies')
    DROP PROCEDURE dbo.[GetCompanies]
GO

CREATE PROCEDURE [dbo].[GetCompanies]
	@SubjectCompanyCode varchar(64)
AS
BEGIN
    SELECT	CUST_Subjects.SubjectCode,
			si.BusinessName,
			CUST_Subjects.StatusId,
			CUST_SubjectsStatus.Description Status
			--CUST_Subjects.Name,Companies.StatusId,CompanyStatus.Description Status
    FROM	CUST_Subjects 
    inner join CUST_SubjectIdentities si on si.SubjectId = CUST_Subjects.SubjectId and si.SubjectIdentityTypeId = 1 
	inner join CUST_SubjectsStatus on CUST_SubjectsStatus.StatusId=CUST_Subjects.StatusId
	WHERE CUST_Subjects.SubjectTypeId IN (1, 2)
END




GO
COMMIT
GO
