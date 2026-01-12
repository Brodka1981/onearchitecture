set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_EventRaised_Insert')
	drop proc USP_EventRaised_Insert
go

create proc [dbo].[USP_EventRaised_Insert] (
	@EventName varchar(250),
	@MessageID int,
	@IsProcessed bit,
	@IsProcessing bit,
	@CompanyCode varchar(64),
	@BrandCode varchar(50),
	@UserName nvarchar(50),
	@Controller varchar(50),
	@Action varchar(50),
	@StartDate datetime,
	@EndDate datetime,
	@AppName varchar(50),
	@ClientIP varchar(50),
	@RequestID varchar(50),
	@SessionID varchar(50),
	@Version varchar(50),
	@HasError bit,
	@Error nvarchar(max) ) as

insert into EventRaised (EventName, MessageID, IsProcessed, IsProcessing, CompanyCode, BrandCode, UserName, Controller, Action, StartDate, EndDate, AppName, ClientIP, RequestID, SessionID, Version, HasError, Error)
values (@EventName, @MessageID, @IsProcessed, @IsProcessing, @CompanyCode, @BrandCode, @UserName, @Controller, @Action, @StartDate, @EndDate, @AppName, @ClientIP, @RequestID, @SessionID, @Version, @HasError, @Error)

select scope_identity() as EventRaisedID
go

commit
