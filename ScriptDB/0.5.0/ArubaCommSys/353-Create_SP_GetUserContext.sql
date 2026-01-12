SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUserContext')
    DROP PROCEDURE dbo.[GetUserContext]
GO

CREATE proc [dbo].[GetUserContext] (@CompanyCode varchar(64), @UserName nvarchar(100)) as
declare @CompanyID int
select @CompanyID = SubjectId from CUST_Subjects where SubjectCode = @CompanyCode and SubjectTypeId in (1, 2)

if @CompanyID is null
	raiserror 50001 'Company does not exist'

select top 1
	UserId,
	UserName,
	StatusId,
	
	SubjectId,
	SubjectCode,
	SubjectTypeId,
	SubjectStatusId,
	
	CompanyId,
	CompanyCode,
	CompanyTypeId,
	CompanyStatusId,
	CompanyCompatibilityLevelId,
	CompanyCerberoCompanyId,
	
	ParentSubjectId,
	ParentSubjectCode,
	ParentSubjectTypeId,
	ParentSubjectStatusId,
	
	ParentSubjectBrandId,
	ParentSubjectBrandCode
	
from	(
-- Case 1: User (Customer or Company operator) is defined in this Architecture
select	1 ViewType,

	Users.UserId,
	Users.UserName,
	Users.StatusId,
	
	CUST_Subjects.SubjectId,
	CUST_Subjects.SubjectCode,
	CUST_Subjects.SubjectTypeId,
	CUST_Subjects.StatusId SubjectStatusId,
	
	Company.SubjectId CompanyId,
	Company.SubjectCode CompanyCode,
	Company.SubjectTypeId CompanyTypeId,
	Company.StatusId CompanyStatusId,
	CompanyOptions.CompatibilityLevelId CompanyCompatibilityLevelId,
	CompanyOptions.CerberoCompanyId CompanyCerberoCompanyId,
	
	ParentSubjects.SubjectId ParentSubjectId,
	ParentSubjects.SubjectCode ParentSubjectCode,
	ParentSubjects.SubjectTypeId ParentSubjectTypeId,
	ParentSubjects.StatusId ParentSubjectStatusId,
	
	CUST_Subjects.ParentSubjectBrandId,
	COMM_Brands.BrandCode ParentSubjectBrandCode
	
from	Users
	
	left join CUST_Subjects
		on CUST_Subjects.SubjectId = Users.SubjectId
	
	inner join CUST_Subjects Company
		on Company.SubjectId = @CompanyID
		
	left join CUST_Subjects ParentSubjects
		on ParentSubjects.SubjectId = CUST_Subjects.ParentSubjectId
	
	left join COMM_Brands
		on COMM_Brands.BrandId = CUST_Subjects.ParentSubjectBrandId
			
	left join CUST_SubjectsCompanyOptions CompanyOptions
		on CompanyOptions.SubjectCompanyId = @CompanyID

where	Users.CompanyId = @CompanyID
and	Users.UserName = @UserName

union

-- Case 2: User (Customer) is defined in other Architecture
select	2 ViewType,
	null UserId,
	null UserName,
	null StatusId,
	
	null SubjectId,
	null SubjectCode,
	null SubjectTypeId,
	null SubjectStatusId,
	
	Company.SubjectId CompanyId,
	Company.SubjectCode CompanyCode,
	Company.SubjectTypeId CompanyTypeId,
	Company.StatusId CompanyStatusId,
	CompanyOptions.CompatibilityLevelId CompanyCompatibilityLevelId,
	CompanyOptions.CerberoCompanyId CompanyCerberoCompanyId,
	
	ParentSubjects.SubjectId ParentSubjectId,
	ParentSubjects.SubjectCode ParentSubjectCode,
	ParentSubjects.SubjectTypeId ParentSubjectTypeId,
	ParentSubjects.StatusId ParentSubjectStatusId,
		
	null ParentSubjectBrandId,
	null ParentSubjectBrandCode
	
from	CUST_Subjects ParentSubjects
	
	inner join CUST_Subjects Company
		on Company.SubjectId = @CompanyID
		
	left join CUST_SubjectsCompanyOptions CompanyOptions
		on CompanyOptions.SubjectCompanyId = @CompanyID

where	ParentSubjects.SubjectId = @CompanyID
and	CompanyOptions.CompatibilityLevelId = 2
) as UserContextView
order by ViewType




GO
COMMIT
GO
