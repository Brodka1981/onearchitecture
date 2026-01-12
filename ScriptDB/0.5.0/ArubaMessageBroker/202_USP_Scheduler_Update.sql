set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_Scheduler_Update')
	drop proc USP_Scheduler_Update
go

create proc USP_Scheduler_Update (
	@SchedulerID int,
	@NextDate datetime,
	@LastExecutionDate datetime,
	@IsRunning bit,
	@CurrentSchedulerExecutionsID int ) as

update Scheduler set
	NextDate = @NextDate,
	LastExecutionDate = @LastExecutionDate,
	IsRunning = @IsRunning,
	CurrentSchedulerExecutionsID = @CurrentSchedulerExecutionsID
where	SchedulerID = @SchedulerID

go

commit
