USE [ArubaVoucher]
GO
/****** Object:  StoredProcedure [dbo].[Search_VoucherUses_Paged_2]    Script Date: 2/21/2019 5:29:18 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[Search_Vouchers_Paged]  
	@Code varchar(100),
	@Description varchar(2000),
	@ExternalCode nvarchar(100),
	@VoucherCampaignID int,
	@DiscountTypeID int,
	@CompanyCode varchar(100),
	@Deleted bit,
	@CreatedFromUtc datetime,
	@CreatedToUtc datetime,
	@SalesAreaCode varchar(100),
	@ProductFamilyCode varchar(100),
	@Username varchar(100),
	@CurrentPage int,
	@PageSize int,	
	@TotRec INT = NULL OUTPUT
AS 
  BEGIN	
   
   declare @from nvarchar(max)
   set @from = 'FROM [dbo].Voucher as V'
   
   declare @where nvarchar(max)
   set @where = ''

	  
	if @Code is not null
		set	@where = 'V.Code=@Code'

	if @Description is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 'V.Description = @Description'
	end

	if @ExternalCode is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 'V.ExternalCode like @ExternalCode'
	end

	if @VoucherCampaignID is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 'V.VoucherCampaignID like @VoucherCampaignID'
	end

	if @DiscountTypeID is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 'V.DiscountTypeID = @DiscountTypeID'
	end

	if @Deleted is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + 'V.Deleted = @Deleted'
	end
	
	if @CreatedFromUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + '@CreatedFromUtc <= V.CreatedOnUtc'
	end

	if @CreatedToUtc is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + '@CreatedToUtc >= V.CreatedOnUtc'
	end

	if @ProductFamilyCode is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where = @where + 
			'(V.AllowOnlyProductFamilyRules = 0) OR
			(V.AllowOnlyProductFamilyRules = 1 
				AND EXISTS( Select 1 from VoucherProductFamilyRule VR 
					Where VR.CompanyCode = @CompanyCode AND VR.ProductFamilyCode = @ProductFamilyCode AND VR.Allow = 1 AND VR.VoucherID = V.ID)
			)'
	end	
	
	if @SalesAreaCode is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + '
			(V.AllowOnlySalesAreaRules = 0) OR
			(V.AllowOnlySalesAreaRules = 1 
				AND EXISTS( Select 1 from VoucherSalesAreaRule VR 
					Where VR.CompanyCode = @CompanyCode AND VR.SalesAreaCode = @SalesAreaCode AND VR.Allow = 1 AND VR.VoucherID = V.ID)
			)'
	end

	if @Username is not null
	begin

		if @where <> ''
			set @where = @where + ' AND '

		set	@where =  @where + '
			(V.AllowOnlyLoginRules = 0) OR
			(V.AllowOnlyLoginRules = 1 
				AND EXISTS( Select 1 from VoucherLoginRule VL 
					Where VL.CompanyCode = @CompanyCode AND VL.Username = @Username AND VL.Allow = 1 AND VL.VoucherID = V.ID)
			)'
	end

	if @where <> ''
		set @where = ' WHERE ' + @where

	declare @count nvarchar(max) 
	set @count = 'SELECT @TotRec = COUNT(*) ' + @from + @where

	declare @query  nvarchar(max) 
	set @query = 'SELECT * FROM  (
			SELECT V.ID, V.Code,V.Description, V.CreatedOnUtc, 
			V.CreatedBy, V.ModifiedOnUtc, V.ModifiedBy,
			ROW_NUMBER() OVER ( ORDER BY V.ID) AS RowNum ' +
			@from + @where + ') as A
		WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage)*@PageSize)+1))
		AND (@CurrentPage is null or (RowNum<=((@CurrentPage+1)*@PageSize)))
		ORDER BY RowNum'
	
	 EXECUTE  sp_executesql  
		@count, 
		N'@Code varchar(100),
		@Description varchar(2000),
		@ExternalCode nvarchar(100),
		@VoucherCampaignID int,
		@DiscountTypeID int,
		@CompanyCode varchar(100),
		@Deleted bit,
		@CreatedFromUtc datetime,
		@CreatedToUtc datetime,
		@SalesAreaCode varchar(100),
		@ProductFamilyCode varchar(100),
		@Username varchar(100),
		@TotRec INT = NULL OUTPUT',
		@Code,
		@Description,
		@ExternalCode,
		@VoucherCampaignID,
		@DiscountTypeID,
		@CompanyCode,
		@Deleted,
		@CreatedFromUtc,
		@CreatedToUtc,
		@SalesAreaCode,
		@ProductFamilyCode,
		@Username,
		@TotRec = @TotRec OUTPUT
		

	 EXECUTE   sp_executesql  
		@query, 
		N'@Code varchar(100),
		@Description varchar(2000),
		@ExternalCode nvarchar(100),
		@VoucherCampaignID int,
		@DiscountTypeID int,
		@CompanyCode varchar(100),
		@Deleted bit,
		@CreatedFromUtc datetime,
		@CreatedToUtc datetime,
		@SalesAreaCode varchar(100),
		@ProductFamilyCode varchar(100),
		@Username varchar(100),
		@CurrentPage int,
		@PageSize int',
		@Code,
		@Description,
		@ExternalCode,
		@VoucherCampaignID,
		@DiscountTypeID,
		@CompanyCode,
		@Deleted,
		@CreatedFromUtc,
		@CreatedToUtc,
		@SalesAreaCode,
		@ProductFamilyCode,
		@Username,
		@CurrentPage,
		@PageSize      
	

  END
