use ArubaRegistry
go

declare @OperationID int,
	@PermissionID int

select	@OperationID = OperationID
from	Operations
where	ServiceName = 'Monitor'
and	OperationName = 'Ping'

select	@PermissionID = PermissionID
from	Permissions
where	Description = 'WriteCustomer'

if not exists (select 1 from OperationPermissions where OperationID = @OperationID and PermissionID = @PermissionID) 
begin
	insert into OperationPermissions (OperationID, PermissionID) values (@OperationID, @PermissionID)
end
go

