set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'AddOrUpdate_SSODestinationServices')
	drop proc AddOrUpdate_SSODestinationServices
go

create proc AddOrUpdate_SSODestinationServices (
	@ServiceName varchar(255),
	@CompanyID varchar(50),
	@CompanyCode varchar(50),
	@BrandID varchar(50),
	@BrandCode varchar(50),
	@DestinationHttpMethod varchar(255),
	@DestinationUrl varchar(255),
	@RequiredBrandCodes varchar(255),
	@RequiredSubjectTypes varchar(255),
	@RequiredRoles varchar(255) ) as

if not exists(select 1 from SSODestinationServices
		where ServiceName = @ServiceName
		and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
		and isnull(BrandID, -1) = isnull(@BrandID, -1) ) begin
	
	insert into SSODestinationServices (ServiceName, CompanyID, CompanyCode, BrandID, BrandCode, DestinationHttpMethod, DestinationUrl, RequiredBrandCodes, RequiredSubjectTypes, RequiredRoles)
	values (@ServiceName, @CompanyID, @CompanyCode, @BrandID, @BrandCode, @DestinationHttpMethod, @DestinationUrl, @RequiredBrandCodes, @RequiredSubjectTypes, @RequiredRoles)
	
end
else begin
	update SSODestinationServices set
		CompanyCode = @CompanyCode,
		BrandCode = @BrandCode,
		DestinationHttpMethod = @DestinationHttpMethod,
		DestinationUrl = @DestinationUrl,
		RequiredBrandCodes = @RequiredBrandCodes,
		RequiredSubjectTypes = @RequiredSubjectTypes,
		RequiredRoles = @RequiredRoles
	where ServiceName = @ServiceName
	and isnull(CompanyID, -1) = isnull(@CompanyID, -1)
	and isnull(BrandID, -1) = isnull(@BrandID, -1)
end
go

commit


