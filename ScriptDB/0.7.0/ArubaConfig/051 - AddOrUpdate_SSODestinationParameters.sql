USE [ArubaConfig]

set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'AddOrUpdate_SSODestinationParameters')
	drop proc AddOrUpdate_SSODestinationParameters
go

create proc AddOrUpdate_SSODestinationParameters (
	@ServiceName varchar(255),
	@CompanyID varchar(50),
	@CompanyCode varchar(50),
	@BrandID varchar(50),
	@BrandCode varchar(50),
	@ParameterName varchar(255),
	@ParameterValue varchar(255)) as

if not exists(select 1 from SSODestinationParameters
		where ServiceName = @ServiceName
		and ParameterName = @ParameterName 
		and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
		and isnull(BrandID, -1) = isnull(@BrandID, -1) ) begin
	
	insert into SSODestinationParameters (ServiceName, CompanyID, CompanyCode, BrandID, BrandCode, ParameterName, ParameterValue)
	values (@ServiceName, @CompanyID, @CompanyCode, @BrandID, @BrandCode, @ParameterName, @ParameterValue)
	
end
else begin
	update SSODestinationParameters set
		CompanyCode = @CompanyCode,
		BrandCode = @BrandCode,
		ParameterName = @ParameterName,
		ParameterValue = @ParameterValue
	where ServiceName = @ServiceName
	and ParameterName = @ParameterName
	and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
	and isnull(BrandID, -1) = isnull(@BrandID, -1)
end
go

commit


