SET XACT_ABORT ON
BEGIN TRAN
GO

set identity_insert Users on

if not exists (select 1 from Users where Username = 'anonymous@aruba.it') begin
	insert into Users (UserID, Username, SubjectID, StatusID, CompanyID, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
	values (1,'anonymous@aruba.it', 1, 1, 1, getdate(), 'system', getdate(), 'system')
end
GO

if not exists (select 1 from UserRoles where Username = 'anonymous@aruba.it' and RoleID = 1) 
begin	
	insert into UserRoles (Username, RoleID, UserID) values ('anonymous@aruba.it', 1, 1)
end
GO

if not exists (select 1 from Users where Username = 'admin-cart@aruba.it') 
begin
	insert into Users (UserID,Username, SubjectID, StatusID, CompanyID, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
	values (2,'admin-cart@aruba.it', 1, 1, 1, getdate(), 'system', getdate(), 'system')
end
GO

if not exists (select 1 from UserRoles where Username = 'admin-cart@aruba.it' and RoleID = 3) begin	
	insert into UserRoles (Username, RoleID, UserID) values ('admin-cart@aruba.it', 3, 2)
end
GO
if not exists (select 1 from UserRoles where Username = 'admin-cart@aruba.it' and RoleID = 1) 
begin	
	insert into UserRoles (Username, RoleID, UserID) values ('admin-cart@aruba.it', 1, 2)
end
GO

if not exists (select 1 from Users where Username = 'admin-custarea@aruba.it') begin
	insert into Users (UserID,Username, SubjectID, StatusID, CompanyID, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy)
	values (3,'admin-custarea@aruba.it', 1, 1, 1, getdate(), 'system', getdate(), 'system')
end
GO

if not exists (select 1 from UserRoles where Username = 'admin-custarea@aruba.it' and RoleID = 3) 
begin	
	insert into UserRoles (Username, RoleID, UserID) values ('admin-custarea@aruba.it', 3, 3)
end
GO
if not exists (select 1 from UserRoles where Username = 'admin-custarea@aruba.it' and RoleID = 1) begin	
	insert into UserRoles (Username, RoleID, UserID) values ('admin-custarea@aruba.it', 1, 3)
end
GO

set identity_insert Users off

GO
COMMIT
GO
