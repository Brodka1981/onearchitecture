set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Finish')
	drop proc USP_MessageQueue_Finish
go

create proc USP_MessageQueue_Finish (
	@MessageID int,
	@IsSuccess bit,
	@HasError bit,
	@Error nvarchar(max),
	@HasReverseError bit,
	@ReverseError nvarchar(max),
	@IsReversed bit,
	@IsToRetry bit,
	@NextAttempDelaySec int,
	@Result nvarchar(max) ) as

declare	@UpdateDate datetime = getdate(),
	@EndDate datetime = getdate(),
	@IsRunning bit = 0,
	@IsReversing bit = 0

update MessageQueue set 
	UpdateDate = @UpdateDate,
	EndDate = @EndDate,
	IsRunning = @IsRunning,
	IsReversing = @IsReversing,
	IsSuccess = @IsSuccess,
	HasError = @HasError,
	Error = @Error,
	HasReverseError = @HasReverseError,
	ReverseError = @ReverseError,
	IsReversed = @IsReversed,
	IsToRetry = @IsToRetry,
	NextAttempDelaySec = @NextAttempDelaySec,
	Result = @Result
where MessageID = @MessageID
go

commit

