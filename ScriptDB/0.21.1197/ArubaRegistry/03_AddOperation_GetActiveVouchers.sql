USE [ArubaRegistry]
GO
SET XACT_ABORT ON

BEGIN TRAN

-- add new api.aruba.it operation "GetActiveVouchers" for service "Voucher"
-- fill operations
declare @ServiceName varchar(64)='Voucher', @OperationName varchar(64)='GetActiveVouchers', @sourceOperId int=146
if not exists (select * from Operations where ServiceName = @ServiceName and OperationName = @OperationName)
	insert into Operations (ServiceName, OperationName)
	select @ServiceName, @OperationName
declare @operId int
select @operId = OperationID from Operations where ServiceName = @ServiceName and OperationName = @OperationName
-- fill OperationPermissions
insert into OperationPermissions (OperationID, PermissionID)
select @operId, ps.PermissionID
from OperationPermissions ps
left join OperationPermissions pt on pt.OperationID = @operId and pt.PermissionID = ps.PermissionID
where ps.OperationID = @sourceOperId and pt.OperationPermissionsID is null

COMMIT TRAN
GO
