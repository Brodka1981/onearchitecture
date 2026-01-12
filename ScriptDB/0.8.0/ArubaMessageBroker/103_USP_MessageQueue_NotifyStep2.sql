USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_NotifyStep2')
	drop proc USP_MessageQueue_NotifyStep2
go

create proc USP_MessageQueue_NotifyStep2 (
	@MessageID int,
	@Step int,
	
	@IsRunning bit,
	@IsReversing bit,
	@HasError bit,
	@Error nvarchar(max),
	@HasReverseError bit,
	@ReverseError nvarchar(max),
	@IsToRetry bit,
	@NextAttempDelaySec int,
	
	@Step_Start bit,
	@Step_Finish bit,
	
	@Step_IsRunning bit,
	@Step_IsReversing bit,
	@Step_IsSuccess bit,
	@Step_HasError bit,
	@Step_Error nvarchar(max),
	@Step_HasReverseError bit,
	@Step_ReverseError nvarchar(max),
	@Step_IsReversed bit,
	@Step_IsToRetry bit,
	@Step_NextAttempDelaySec int,
	
	@Step_Result nvarchar(max),
	@Step_ObjectState nvarchar(max),
	@Step_Parameters nvarchar(max)
	) as

declare	@UpdateDate datetime = getdate(),
	@Step_StartDate datetime = getdate(),
	@Step_EndDate datetime = getdate(),
	@Step_IsProcessed bit = 1
	

update MessageQueue set 
	UpdateDate = @UpdateDate, 
	CurrentStep = @Step, 
	IsRunning = @IsRunning, 
	IsReversing = @IsReversing, 
	HasError = @HasError, 
	Error = @Error, 
	HasReverseError = @HasReverseError,
	ReverseError = @ReverseError,
	IsToRetry = @IsToRetry,
	NextAttempDelaySec = @NextAttempDelaySec
where	MessageID = @MessageID

update MessageQueueDetail set 
	UpdateDate = @UpdateDate,
	StartDate = case when @Step_Start = 1 then @Step_StartDate else StartDate end,
	EndDate = case when @Step_Finish = 1 then @Step_EndDate else EndDate end,
	IsProcessed = @Step_IsProcessed,
	IsRunning = @Step_IsRunning,
	IsReversing = @Step_IsReversing,
	IsSuccess = @Step_IsSuccess,
	HasError = @Step_HasError,
	Error = @Step_Error,
	HasReverseError = @Step_HasReverseError,
	ReverseError = @Step_ReverseError,
	IsReversed = @Step_IsReversed,
	IsToRetry = @Step_IsToRetry,
	NextAttempDelaySec = @Step_NextAttempDelaySec,
	Result = @Step_Result,
	ObjectState = @Step_ObjectState,
	OperationParameters = @Step_Parameters
where	MessageID = @MessageID
and	Step = @Step
go

commit

