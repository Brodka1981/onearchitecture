USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_UpdateStayAlive')
	drop proc USP_MessageQueue_UpdateStayAlive
go

create proc USP_MessageQueue_UpdateStayAlive (
	@MessageID int ) as

declare	@UpdateDate datetime = getdate()

update MessageQueue set
	UpdateDate = @UpdateDate
where MessageID = @MessageID
go

commit
