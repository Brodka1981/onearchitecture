SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrderElement')
    DROP PROCEDURE dbo.[InsertOrderElement]
GO

CREATE PROCEDURE [dbo].[InsertOrderElement]
	@OrderID int,
	@ElementNumber int,
	@ParentElementNumber int,
	@ContractID int, 
	@ContractElementID int,
	@ProductCode varchar(50),	
	@Quantity int,
	@Periods int, 		
	@Description nvarchar(250),
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64),
	@ProductVariantCode varchar(50)
AS
BEGIN
	
	declare @ProductID as int
	
	select @ProductID=max(ProductID)
	  from COMM_Products
	 where ProductCode=@ProductCode		
	
	DECLARE @ProductVariantID as int
	
	SELECT @ProductVariantID = ProductVariantID
	FROM COMM_ProductVariant
	WHERE ProductVariantCode = @ProductVariantCode
	
	INSERT INTO [COMM_OrderElements]
           ([OrderID],[ElementNumber],[ParentElementNumber],[ContractID],[ContractElementID],
            [ProductID],[Quantity],[Periods], 
            [CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModifiedBy],[Description],[ProductVariantID])
    VALUES
	   (@OrderID,@ElementNumber,@ParentElementNumber,@ContractID,@ContractElementID,
	    @ProductID,@Quantity,@Periods,
	    @CreatedOnUtc,@CreatedBy,@CreatedOnUtc,@CreatedBy,@Description,@ProductVariantID) 	

END



GO
COMMIT
GO
