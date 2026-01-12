SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetLoggedCustomerInfo')
    DROP PROCEDURE dbo.[GetLoggedCustomerInfo]
GO

CREATE procedure [dbo].[GetLoggedCustomerInfo]
	@Username nvarchar(50),
	@CompanyId Int
as
Begin
	
	Select cid.FirstName,cid.LastName,cid.Email,cid.BusinessName, Users.UserName,cid.SubjectIdentityLegalTypeId 
	from	CUST_Subjects as CU 
		inner join CUST_SubjectIdentities as CID
			on cu.SubjectId = cid.SubjectId
			and cid.SubjectIdentityTypeId = 1
		inner join Users
			on Users.SubjectId = CU.SubjectId
	where Users.CompanyId = @CompanyId
	and Users.Username = @Username

end




GO
COMMIT
GO
