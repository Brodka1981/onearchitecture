USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_FixIsRunning')
	drop proc USP_MessageQueue_FixIsRunning
go

create proc USP_MessageQueue_FixIsRunning (
	@MessageID int ) as

update MessageQueue set
	IsRunning = 0
where MessageID = @MessageID
and IsRunning = 1

update MessageQueueDetail set
	IsRunning = 0
where MessageID = @MessageID
and IsRunning = 1

go

commit
