use ArubaMessageBroker
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_Pick_Next_Scheduler')
	drop proc USP_Pick_Next_Scheduler
go

create proc USP_Pick_Next_Scheduler (@ConsoleID int, @PreviousSchedulerID int) as
	
	begin tran
	
	declare @dateNow datetime = getdate(),
		@SchedulerID int
	
	select	top 1 @SchedulerID = SchedulerID
	from	Scheduler with(updlock, readpast)
	where	ConsoleID = @ConsoleID
	and	Enabled = 1
	and	isnull(IsRunning, 0) = 0
	and	@dateNow >= InitialDate
	and	(@dateNow < ExpiryDate or ExpiryDate is null)
	
	and	isnull(NextDate, InitialDate) < @dateNow
	and	(SchedulerID <> @PreviousSchedulerID or @PreviousSchedulerID is null)
	
	order by isnull(NextDate, InitialDate), SchedulerID
	
	update Scheduler set
		IsRunning = 1,
		UpdateDate = @dateNow
	where	SchedulerID = @SchedulerID
	
	select	*
	from	Scheduler
	where	SchedulerID = @SchedulerID
	
	commit
go

commit
go
