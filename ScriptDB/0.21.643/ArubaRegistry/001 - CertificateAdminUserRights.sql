USE [ArubaRegistry]
GO

SET XACT_ABORT ON

BEGIN TRAN

declare @UserName nvarchar(50) = 'admin-certificate@aruba.it', @RoleName varchar(64) = 'CertificateRole', @ServiceName varchar(64) = 'SslCertificate'

-- list of required permissions for role
declare @opers table (OperName varchar(64) primary key, PermName varchar(64), OperationId int, PermissionId int)
insert into @opers (OperName, PermName) 
select 'GetSslCertificateStored', 'CertificateDomainsPermission' union all
select 'PostSslCertificateCustomInstallation', 'CertificateCustomInstallation' union all
select 'PostSslCertificateCustomUninstallation', 'CertificateCustomUninstallation' union all
select 'GetSslInstallationsOnDomain', 'CertificateGetInstallationsOnDomain' union all
select 'GetFixSslInstallationsErrors', 'CertificateGetInstallationsOnDomain' union all
select 'PostSslCertificateRevocation', 'CertificateRevokeOnDomain'

-- get User and create it if necessary
declare @UserId int
select @UserId = UserId from Users where UserName = @UserName
If @UserId is null
Begin
	insert into Users (Username, SubjectId, StatusId, CompanyId, CreatedOnUtc, CreatedBy, ModifyOnUtc, ModifiedBy, UserDefined)
	select @UserName, 1, 1, 1, getdate(), 'admin-infrastructure@aruba.it', getdate(), 'admin-infrastructure@aruba.it', 1
	select @UserId = @@IDENTITY
End

-- get Role and create it if necessary
declare @RoleId int
select @RoleId = RoleID from Roles where Description = @RoleName
If @RoleId is null
Begin
	insert into Roles (Description, UserDefined)
	select @RoleName, 1
	select @RoleId = @@IDENTITY
End

-- add UserRole
if not exists (select * from UserRoles where RoleID = @RoleId and UserId = @UserId)
	insert into UserRoles(Username, RoleID, UserId)
	select @UserName, @RoleId, @UserId

-- insert necessary Permissions
insert into Permissions (Description, UserDefined)
select distinct t.PermName, 1
from @opers t
where not exists (select * from Permissions where Description = t.PermName)

-- get Permissions IDs
update t 
set t.PermissionId = p.PermissionID
from @opers t
join Permissions p on p.Description = t.PermName

-- insert necessary Operations
insert into Operations (ServiceName, OperationName)
select @ServiceName, t.OperName
from @opers t
where not exists (select * from Operations where ServiceName = @ServiceName and OperationName = t.OperName)

-- get Operations IDs
update t 
set t.OperationId = o.OperationID
from @opers t
join Operations o on o.ServiceName = @ServiceName and OperationName = t.OperName

-- insert necessary data to RolePermissions
insert into RolePermissions (RoleID, PermissionID)
select @RoleId, t.PermissionId
from @opers t
left join RolePermissions rp on rp.RoleID = @RoleId and rp.PermissionID=t.PermissionId
where rp.RolePermissionID is null

-- insert necessary data to OperationPermissions
insert into OperationPermissions (OperationID, PermissionID)
select t.OperationId, t.PermissionId
from @opers t
left join OperationPermissions op on op.OperationID = t.OperationId and op.PermissionID = t.PermissionId
where op.OperationPermissionsID is null

--select * from @opers

COMMIT TRAN
GO
