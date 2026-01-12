set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueueDetail_Insert')
	drop proc USP_MessageQueueDetail_Insert
go

create proc USP_MessageQueueDetail_Insert (
	@MessageID int,
	@Step int,
	@OperationClassName varchar(250),
	@OperationParameters nvarchar(max),
	@CanReverse bit,
	@CanRetry bit,
	@CurrentAttemp int,
	@MaxAttemps int,
	@NextAttempDelaySec int ) as

declare	@InsertDate datetime = getdate(),
	@IsProcessed bit = 0,
	@IsRunning bit = 0,
	@IsReversing bit = 0

if not exists(select 1 from MessageQueueDetail where MessageID = @MessageID and Step = @Step) begin
	insert into MessageQueueDetail (MessageID, Step, OperationClassName, OperationParameters, CanReverse, CanRetry, CurrentAttemp, MaxAttemps, NextAttempDelaySec, InsertDate, IsProcessed, IsRunning, IsReversing)
	values(@MessageID, @Step, @OperationClassName, @OperationParameters, @CanReverse, @CanRetry, @CurrentAttemp, @MaxAttemps, @NextAttempDelaySec, @InsertDate, @IsProcessed, @IsRunning, @IsReversing)
end
else begin
	update MessageQueueDetail set
		OperationClassName = @OperationClassName,
		OperationParameters = @OperationParameters,
		CanReverse = @CanReverse,
		CanRetry = @CanRetry,
		CurrentAttemp = @CurrentAttemp,
		MaxAttemps = @MaxAttemps,
		NextAttempDelaySec = @NextAttempDelaySec,
		InsertDate = @InsertDate,
		IsRunning = @IsRunning,
		IsReversing = @IsReversing
	where MessageID = @MessageID
	and Step = @Step
end
go

commit

