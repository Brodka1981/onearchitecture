set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Finish_SysError')
	drop proc USP_MessageQueue_Finish_SysError
go

create proc USP_MessageQueue_Finish_SysError (
	@MessageID int,
	@SysError nvarchar(max) ) as

declare	@UpdateDate datetime = getdate(),
	@EndDate datetime = getdate(),
	@IsRunning bit = 0,
	@IsReversing bit = 0,
	@IsSuccess bit = 0,
	@HasError bit = 1

update MessageQueue set 
	UpdateDate = @UpdateDate,
	EndDate = @EndDate,
	IsRunning = @IsRunning,
	IsReversing = @IsReversing,
	IsSuccess = @IsSuccess,
	HasError = @HasError,
	SysError = @SysError
where MessageID = @MessageID
go

commit

