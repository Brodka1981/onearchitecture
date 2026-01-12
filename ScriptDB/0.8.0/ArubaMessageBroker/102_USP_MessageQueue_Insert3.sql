USE [ArubaMessageBroker]
go

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_MessageQueue_Insert3')
	drop proc USP_MessageQueue_Insert3
go

create proc [dbo].[USP_MessageQueue_Insert3] (
	@WorkflowClassAssembly varchar(250),
	@WorkflowClassName varchar(250),
	@WorkflowParameters nvarchar(max),
	@MessageBrokerRequest nvarchar(max),
	@ParentMessageID int,
	@IsAsync bit,
	
	@ReferenceID int,
	@ReferenceValue varchar(50),
	@ClientIP varchar(50),
	@AppName varchar(50),
	@Login varchar(50),
	@CompanyID int,
	@SessionID varchar(50),
	@RequestID varchar(50),
	@Controller varchar(50),
	@Action varchar(50),
	@Version varchar(50),
	@QueueConfigName varchar(50),
	
	@MsgProvider varchar(50),
	@CallerIP varchar(50) ) as

declare	@InsertDate datetime = getdate(),
	@IsProcessed bit = 0,
	@IsRunning bit = 0,
	@IsReversing bit = 0

insert into MessageQueue (WorkflowClassAssembly, WorkflowClassName, WorkflowParameters, MessageBrokerRequest, ParentMessageID, IsAsync, ReferenceID, ReferenceValue, ClientIP, AppName, Login, CompanyID, SessionID, InsertDate, IsProcessed, IsRunning, IsReversing, RequestID, Controller, Action, Version, QueueConfigName, InitialMsgProvider, MsgProvider, CallerIP)
values (@WorkflowClassAssembly, @WorkflowClassName, @WorkflowParameters, @MessageBrokerRequest, @ParentMessageID, @IsAsync, @ReferenceID, @ReferenceValue, @ClientIP, @AppName, @Login, @CompanyID, @SessionID, @InsertDate, @IsProcessed, @IsRunning, @IsReversing, @RequestID, @Controller, @Action, @Version, @QueueConfigName, @MsgProvider, @MsgProvider, @CallerIP)

select scope_identity() as MessageID

go

commit

