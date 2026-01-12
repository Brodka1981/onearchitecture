USE [ArubaRegistry]
set xact_abort on
set nocount on
set transaction isolation level read uncommitted

begin try
begin transaction

declare @Debug int = 0

DECLARE @OperationID INT
SELECT @OperationID = [OperationID] FROM [Operations] WHERE [ServiceName] = 'Order' AND [OperationName] = 'GetFrescomOrders'

if @OperationID is not null
	begin
		DELETE FROM [OperationPermissions] WHERE [OperationID] = @OperationID

		DELETE FROM [Operations] WHERE [OperationID] = @OperationID
	end

if(@Debug = 1)
 select * FROM [Operations] WHERE [ServiceName] = 'Order' AND [OperationName] = 'GetFrescomOrders'


if(@Debug = 0)
commit transaction
else
rollback transaction

end try
begin catch
rollback transaction
declare @ErrorMessage nvarchar(4000);
declare @ErrorSeverity int;
declare @ErrorState int;

select
@ErrorMessage = ERROR_MESSAGE(),
@ErrorSeverity = ERROR_SEVERITY(),
@ErrorState = ERROR_STATE();

raiserror(@ErrorMessage,
@ErrorSeverity,
@ErrorState)
return
end catch