set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_EventRaised_Update')
	drop proc USP_EventRaised_Update
go

create proc [dbo].[USP_EventRaised_Update] (
	@EventRaisedID int,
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

update EventRaised set
	EventName = @EventName,
	MessageID = @MessageID,
	IsProcessed = @IsProcessed,
	IsProcessing = @IsProcessing,
	CompanyCode = @CompanyCode,
	BrandCode = @BrandCode,
	UserName = @UserName,
	Controller = @Controller,
	Action = @Action,
	StartDate = @StartDate,
	EndDate = @EndDate,
	AppName = @AppName,
	ClientIP = @ClientIP,
	RequestID = @RequestID,
	SessionID = @SessionID,
	Version = @Version,
	HasError = @HasError,
	Error = @Error
where EventRaisedID = @EventRaisedID

go

commit
