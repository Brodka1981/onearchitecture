set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

declare @dateNextDay datetime = getdate()

declare @SchedulerID int,
	@Name nvarchar(250) = 'DEDICATEDSERVER_VDS_PROVISIONING',
	@UM	char(2) = 'MI',
	@NextQuantity	int = 10

-------	
select @SchedulerID = SchedulerID
from Scheduler
where Name = @Name

if @SchedulerID is null begin
	print 'nessuna operazione eseguita'
end
else begin
	update Scheduler set
		UM = @UM,
		NextQuantity = @NextQuantity
	where SchedulerID = @SchedulerID
	
	print 'schedulazione del wf aggiornata a 1/' + cast(@NextQuantity as nvarchar(10)) + ' ' + @UM

end
go

commit
go


