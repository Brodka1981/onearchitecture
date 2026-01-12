use ArubaMessageBroker
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_FixDiedSchedulers')
	drop proc USP_FixDiedSchedulers
go


create proc USP_FixDiedSchedulers (
	@ConsoleID int,
	@CheckSchedulerRunningEffectiveSec int ) as

declare @dateNow datetime = getdate()

if isnull(@CheckSchedulerRunningEffectiveSec, 0) <= 300
	set @CheckSchedulerRunningEffectiveSec = 300

update Scheduler set
	IsRunning = 0
where	ConsoleID = @ConsoleID
and	Enabled = 1
and	@dateNow >= InitialDate
and	(@dateNow < ExpiryDate or ExpiryDate is null)
and	IsRunning = 1
and	datediff(s, UpdateDate, getdate()) > @CheckSchedulerRunningEffectiveSec
go

commit
go
