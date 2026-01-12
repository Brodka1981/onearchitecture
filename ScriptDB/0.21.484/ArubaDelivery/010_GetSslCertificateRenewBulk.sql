USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSslCertificateRenewBulk')
DROP PROCEDURE GetSslCertificateRenewBulk
GO

CREATE PROCEDURE [dbo].[GetSslCertificateRenewBulk]
	@FromGeneratedOnUtc datetime2(7),
	@ToGeneratedOnUtc datetime2(7),
	@FromExpiresOnUtc datetime2(7),
	@ToExpiresOnUtc datetime2(7),
	@SslCertificateServiceStatusID int,
	@SortField varchar(max),
	@SortAscending bit = 1,
	@CurrentPage int = NULL,
	@PageSize int = NULL,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	/* REMARKS: required for edmx */
	declare @NullableDatetime2  datetime2(7) 
	if 1 = 2
		SELECT  
			0 as SslCertificateServiceStatusID,
			'' as DomainName,
			@NullableDatetime2 as GeneratedOnUtc,
			0 as ServiceID, 
			@NullableDatetime2 as ExpiresOnUtc,
			0 as CustomerID,
			0 as CompanyID
			

   declare @from nvarchar(max)
   set @from = 'FROM Services {s} ' + 
			   'JOIN SslCertificateServices {ss} ' +
			   'ON {s}.ServiceID = {ss}.ServiceID '
   
   declare @where nvarchar(max)
   set @where = '{ss}.NotRenew = 0 '

	if @FromGeneratedOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {ss}.GeneratedOnUtc >= @FromGeneratedOnUtc '
	end

	if @ToGeneratedOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {ss}.GeneratedOnUtc <= @ToGeneratedOnUtc '
	end
	
	if @FromExpiresOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {s}.ExpiresOnUtc >= @FromExpiresOnUtc '
	end

	if @ToExpiresOnUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + ' {s}.ExpiresOnUtc <= @ToExpiresOnUtc '
	end

	if @SslCertificateServiceStatusID is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 
			' {ss}.SslCertificateServiceStatusID = @SslCertificateServiceStatusID '
	end

	if @where <> ''
		set @where = @where + ' AND '

		set @where =  'WHERE ' + @where + ' NOT EXISTS (
			SELECT 1 ' + replace(replace(@from,'{s}','s2'), '{ss}','ss2')  +  
			'WHERE ss2.DomainName = {ss}.DomainName AND s2.ServiceID > {s}.ServiceID )'

	set @from = replace(replace(@from, '{s}', 's1'), '{ss}', 'ss1')
	set @where = replace(replace(@where, '{s}', 's1'), '{ss}', 'ss1')

	declare @count nvarchar(max) 
	set @count = 'SELECT @TotRec = COUNT(*) ' + @from + @where

	declare @query  nvarchar(max) 
	set @query = 'SELECT * FROM  (
			SELECT 		
				ss1.SslCertificateServiceStatusID,
				ss1.DomainName,
				ss1.GeneratedOnUtc,
				s1.ServiceID, 
				s1.ExpiresOnUtc,
				s1.CustomerID, 
				s1.CompanyID, 
				ROW_NUMBER() OVER ( ORDER BY ' + 
					case @SortField
						when 'GeneratedOnUtc' then 'ss1.GeneratedOnUtc' 
						when 'ExpiresOnUtc' then 's1.ExpiresOnUtc' 
						else 'ss1.DomainName' end +  
					case @SortAscending  when 0 then ' DESC' else ' ASC' end + 
				') AS RowNum ' + @from + @where + ') as A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		ORDER BY RowNum'
	
	 EXECUTE  sp_executesql  
		@count, 
	N'@FromGeneratedOnUtc datetime2(7),
		@ToGeneratedOnUtc datetime2(7),
		@FromExpiresOnUtc datetime2(7),
		@ToExpiresOnUtc datetime2(7),
		@SslCertificateServiceStatusID int,	
		@TotRec INT = NULL OUTPUT',
		@FromGeneratedOnUtc,
		@ToGeneratedOnUtc,
		@FromExpiresOnUtc,
		@ToExpiresOnUtc,
		@SslCertificateServiceStatusID,	
		@TotRec = @TotRec OUTPUT
		
	 EXECUTE   sp_executesql  
		@query, 
		N'@FromGeneratedOnUtc datetime2(7),
		@ToGeneratedOnUtc datetime2(7),
		@FromExpiresOnUtc datetime2(7),
		@ToExpiresOnUtc datetime2(7),
		@SslCertificateServiceStatusID int,
		@SortField varchar(max),
		@SortAscending bit = 1,
		@CurrentPage int,
		@PageSize int',
		@FromGeneratedOnUtc,
		@ToGeneratedOnUtc,
		@FromExpiresOnUtc,
		@ToExpiresOnUtc,
		@SslCertificateServiceStatusID,	
		@SortField,
		@SortAscending,
		@CurrentPage,
		@PageSize      

	END
GO


