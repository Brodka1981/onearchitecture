USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateInstallationBulk')
DROP PROCEDURE GetSslCertificateInstallationBulk
GO

CREATE PROCEDURE [dbo].[GetSslCertificateInstallationBulk]
	@FromProvisioningOnUtc datetime2(7),
	@ToProvisioningOnUtc datetime2(7),
	@SslCertificateInstallServiceStatusID int,
	@SslCertificateInstallServiceHostingTypeID int,
	@SortField varchar(max),
	@SortAscending bit = 1,
	@CurrentPage int = NULL,
	@PageSize int = NULL,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	/* REMARKS: required for edmx */
	--declare @NullableDatetime2  datetime2(7) 
	if 1 = 2
		SELECT  
			0 as CustomerID,
			0 as CompanyID,
			0 as ServiceID, 
			0 as SslCertificateServiceStatusID,
			'' as DomainName,		
			0 as SslCertificateInstallServiceStatusID,
			0 as SslCertificateInstallServiceHostingTypeID,
			'' as DomainName_Install,
			GETDATE() as ProvisioningOnUtc		
			
			

   declare @from nvarchar(max)
   set @from = 'FROM SslCertificateInstallServices {ssi} ' +
			   'JOIN Services {s} ' + 
			   'ON {s}.ServiceID = {ssi}.ServiceID '			  
   
   declare @where nvarchar(max)
    set @where = ''

	if @FromProvisioningOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {ssi}.ProvisioningOnUtc >= @FromProvisioningOnUtc '
	end

	if @ToProvisioningOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {ssi}.ProvisioningOnUtc <= @ToProvisioningOnUtc '
	end
	
	if @SslCertificateInstallServiceStatusID is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 
			' {ssi}.SslCertificateInstallServiceStatusID = @SslCertificateInstallServiceStatusID '
	end

	if @SslCertificateInstallServiceHostingTypeID is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 
			' {ssi}.SslCertificateInstallServiceHostingTypeID = @SslCertificateInstallServiceHostingTypeID '
	end

	if @where <> ''
		set @where = @where + ' AND '

	set @where =  'WHERE ' + @where + ' NOT EXISTS (
		SELECT 1 ' + replace(replace(replace(@from,'{s}','s2'), '{ss}','ss2'), '{ssi}', 'ssi2')  +  
		'WHERE ssi2.DomainName = {ssi}.DomainName AND s2.ServiceID > {s}.ServiceID )'

	set @from = @from  +
		'JOIN SslCertificateServices {ss} ' +
		'ON {s}.ParentServiceID = {ss}.ServiceID '

	set @from = replace(replace(replace(@from, '{s}', 's1'), '{ss}', 'ss1'), '{ssi}', 'ssi1')
	set @where = replace(replace(replace(@where, '{s}', 's1'), '{ss}', 'ss1'), '{ssi}', 'ssi1')

	declare @count nvarchar(max) 
	set @count = 'SELECT @TotRec = COUNT(*) ' + @from + @where

	declare @query  nvarchar(max) 
	set @query = 'SELECT * FROM  (
			SELECT 		
				s1.CustomerID, 
				s1.CompanyID, 
				ss1.ServiceID, 
				ss1.SslCertificateServiceStatusID,
				ss1.DomainName,		
				ssi1.SslCertificateInstallServiceStatusID,
				ssi1.SslCertificateInstallServiceHostingTypeID,
				ssi1.DomainName as DomainName_Install,
				ssi1.ProvisioningOnUtc,				
				ROW_NUMBER() OVER ( ORDER BY ' + 
					case @SortField
						when 'ProvisioningOnUtc' then 'ssi1.ProvisioningOnUtc' 
						else 'ssi1.DomainName' end +  
					case @SortAscending  when 0 then ' DESC' else ' ASC' end + 
				') AS RowNum ' + @from + @where + ') as A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		ORDER BY RowNum'
	
	--select @count
	--select @query

	 EXECUTE  sp_executesql  
		@count, 
		N'@FromProvisioningOnUtc datetime2(7),
		@ToProvisioningOnUtc datetime2(7),
		@SslCertificateInstallServiceStatusID int,
		@SslCertificateInstallServiceHostingTypeID int,
		@TotRec INT = NULL OUTPUT',
		@FromProvisioningOnUtc,
		@ToProvisioningOnUtc,
		@SslCertificateInstallServiceStatusID,
		@SslCertificateInstallServiceHostingTypeID,
		@TotRec = @TotRec OUTPUT
		
	 EXECUTE   sp_executesql  
		@query, 
		N'@FromProvisioningOnUtc datetime2(7),
		@ToProvisioningOnUtc datetime2(7),
		@SslCertificateInstallServiceStatusID int,
		@SslCertificateInstallServiceHostingTypeID int,
		@SortField varchar(max),
		@SortAscending bit = 1,
		@CurrentPage int,
		@PageSize int',
		@FromProvisioningOnUtc,
		@ToProvisioningOnUtc,
		@SslCertificateInstallServiceStatusID,
		@SslCertificateInstallServiceHostingTypeID,
		@SortField,
		@SortAscending,
		@CurrentPage,
		@PageSize      

	END
GO


