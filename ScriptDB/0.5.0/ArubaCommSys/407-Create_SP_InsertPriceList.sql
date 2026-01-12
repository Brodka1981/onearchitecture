SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPriceList')
    DROP PROCEDURE dbo.[InsertPriceList]
GO

CREATE PROCEDURE [dbo].[InsertPriceList]
	@PriceListCode varchar(50),
	@Name nvarchar(50),
	@CurrencyCode varchar(64),
	@BrandCode varchar(64),
	@CompanyCode varchar(64),
	@CreatedBy varchar(64)	
AS
BEGIN
	declare @BrandID as int
	select	@BrandID=max(BrandID)
	from	COMM_Brands  
	where	BrandCode=@BrandCode
	 
	declare @CompanyID as int
	select	@CompanyID=max(SubjectID)
	from	CUST_Subjects 
	where	SubjectCode=@CompanyCode
	and		SubjectTypeId in (1,2)
	   
	declare @CurrencyID as int
	select	@CurrencyID = CurrencyID
	from	COMM_Currencies
	where	CurrencyCode = @CurrencyCode	   
	   
	SET NOCOUNT ON

	INSERT INTO [dbo].[COMM_PriceLists]
           ([PriceListCode]
           ,[Name]
           ,[CurrencyID]
           ,[BrandID]
           ,[CompanyID]
		   ,[CreatedBy]
		   ,[CreatedOnUtc])
     VALUES
           (@PriceListCode
           ,@Name
           ,@CurrencyID
           ,@BrandID
           ,@CompanyID
		   ,@CreatedBy
		   ,GETUTCDATE())

END



GO
COMMIT
GO
