SET XACT_ABORT ON
BEGIN TRAN
GO

if not exists (select 1 from UserRoles where Username = '9netoperator' and RoleID = 4) begin
	insert into UserRoles (Username, RoleID) values ('9netoperator', 4)
end
GO

if not exists (select 1 from UserRoles where Username = 'anonymous@aruba.it' and RoleID = 1) begin
	insert into UserRoles (Username, RoleID) values ('anonymous@aruba.it', 1)
end
GO

COMMIT
GO
