USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Start2')
	drop proc USP_MessageQueue_Start2
go

create proc USP_MessageQueue_Start2 (
	@MessageID int,
	@CurrentAttemp int,
	@CurrentStep int,
	@MaxAttemps int ) as

declare	@UpdateDate datetime = getdate(),
	@StartDate datetime = getdate(),
	@IsProcessed bit = 1,
	@IsRunning bit = 1,
	@IsReversing bit = 0

update MessageQueue set
	CurrentAttemp = @CurrentAttemp,
	CurrentStep = @CurrentStep,
	MaxAttemps = @MaxAttemps,
	UpdateDate = @UpdateDate, 
	StartDate = @StartDate, 
	IsProcessed = @IsProcessed, 
	IsRunning = @IsRunning, 
	IsReversing = @IsReversing
where MessageID = @MessageID
go

commit

