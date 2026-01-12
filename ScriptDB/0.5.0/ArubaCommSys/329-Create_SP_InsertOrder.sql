SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrder')
    DROP PROCEDURE dbo.[InsertOrder]
GO




CREATE PROCEDURE [dbo].[InsertOrder]
	@CustomerCode varchar(64),	
	@CompanyCode varchar(64), 
	@BrandCode varchar(64), 
	@Description nvarchar(250), 
	@MainCategoryID int,			
	@CurrencyCode varchar(50),
	@TotalPriceBeforeVat decimal(18,2),
	@TotalPriceWithVat decimal(18,2),	
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@OrderID INT = NULL OUTPUT,
	@OrderCode varchar(64) = NULL OUTPUT,
	@CompanyPaymentConditionID INT
AS
BEGIN	

	declare @CompanyID as int
	select @CompanyID=max(SubjectID)
	  from CUST_Subjects 
	 where SubjectCode=@CompanyCode
	   and SubjectTypeId=2
	
	declare @BrandID as int
	select @BrandID=max(BrandID)
	  from COMM_Brands  
	 where BrandCode=@BrandCode	   
	
	declare @CurrencyID as int
	select @CurrencyID=max(CurrencyID)
	  from COMM_Currencies 
	 where CurrencyCode=@CurrencyCode 

	--declare @OrderCode varchar(64)
	exec GetNextNumber @CompanyId, @BrandId, 'ORDERS', @ReturnCode = @OrderCode output

	
	INSERT INTO [COMM_Orders]
           ([PurchaserSubjectID],[SellerSubjectID],[SellerBrandID],
            [Description],[MainCategoryID],
            [StatusID],
            [BillingStatusID],[ProcessedOnUct],[CurrencyID],[TotalPriceBeforeVat],[TotalPriceWithVat],
            [CreatedOnUtc],[CreatedBy],[ModifiedOnUct],[ModifiedBy],OrderCode,OrderPaymentStatusID,CompanyPaymentConditionID)
     VALUES
           ((select SubjectId from CUST_Subjects where SubjectTypeId=4 and SubjectCode = @CustomerCode),@CompanyID,@BrandID,
            @Description,@MainCategoryID,
            1, 
            1,null,@CurrencyID,@TotalPriceBeforeVat,@TotalPriceWithVat,
            @CreatedOnUtc,@CreatedBy,@CreatedOnUtc,@CreatedBy,@OrderCode,1,@CompanyPaymentConditionID)
	
	SET @OrderID = SCOPE_IDENTITY()		
	
END






GO
COMMIT
GO
