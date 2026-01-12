SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCustomerCodeByLogin')
    DROP PROCEDURE dbo.[GetCustomerCodeByLogin]
GO



CREATE proc [dbo].[GetCustomerCodeByLogin] (
@CompanyCode varchar(64), 
@UserName nvarchar(50), 
@CustomerCode varchar(64) out
) as
	select	@CustomerCode = customers.SubjectCode
	from	Users 
	inner join CUST_subjects customers on customers.subjectid = users.subjectid
	inner join CUST_Subjects companies on customers.ParentSubjectId = companies.SubjectId 
	where	companies.SubjectCode = @CompanyCode	and		Users.UserName = @UserName




GO
COMMIT
GO
