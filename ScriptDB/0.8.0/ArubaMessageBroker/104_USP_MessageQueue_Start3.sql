USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Start3')
	drop proc USP_MessageQueue_Start3
go

create proc USP_MessageQueue_Start3 (
	@MessageID int,
	@CurrentAttemp int,
	@CurrentStep int,
	@MaxAttemps int,
	
	@MsgProvider varchar(50),
	@ServerIP varchar(50),
	@ConsoleID varchar(50) ) as

declare	@UpdateDate datetime = getdate(),
	@StartDate datetime = getdate(),
	@IsProcessed bit = 1,
	@IsRunning bit = 1,
	@IsReversing bit = 0

declare @IsAllreadyRunning bit

begin tran
	
select @IsAllreadyRunning = IsRunning
from MessageQueue with(updlock)
where MessageID = @MessageID

if @IsAllreadyRunning = 1 begin
	rollback
	return
end

if @CurrentAttemp > 1 begin
	set nocount on
	exec USP_MessageQueue_SaveAttemp @MessageID
	set nocount off
end

update MessageQueue set
	CurrentAttemp = @CurrentAttemp,
	CurrentStep = @CurrentStep,
	MaxAttemps = @MaxAttemps,
	UpdateDate = @UpdateDate, 
	StartDate = @StartDate, 
	IsProcessed = @IsProcessed, 
	IsRunning = @IsRunning, 
	IsReversing = @IsReversing,
	MsgProvider = @MsgProvider,
	ServerIP = @ServerIP,
	ConsoleID = @ConsoleID
where MessageID = @MessageID

commit

go

commit

