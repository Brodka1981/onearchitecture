set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Update')
	drop proc USP_MessageQueue_Update
go

create proc USP_MessageQueue_Update (
	@MessageID int,
	@CanReverse bit,
	@CanRetry bit,
	@TotalSteps int,
	@MaxAttemps int,
	@NextAttempDelaySec int ) as

declare	@UpdateDate datetime = getdate()

update MessageQueue set 
	CanReverse = @CanReverse,
	CanRetry = @CanRetry,
	TotalSteps = @TotalSteps,
	MaxAttemps = @MaxAttemps,
	NextAttempDelaySec = @NextAttempDelaySec,
	UpdateDate = @UpdateDate
where MessageID = @MessageID
go

commit

