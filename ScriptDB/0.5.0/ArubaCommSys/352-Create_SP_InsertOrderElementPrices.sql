SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrderElementPrices')
    DROP PROCEDURE dbo.[InsertOrderElementPrices]
GO

CREATE PROCEDURE [dbo].[InsertOrderElementPrices]
	@OrderID int,
	@OrderElementNumber int,
	@PriceListElementID int, 
	@PriceModifierRuleID int,
	@VatRateID int,	
	@PriceBeforeVAT decimal(18,2),
	@PriceWithVAT decimal(18,2),
	@CreatedOnUtc datetime, 
	@CreatedBy varchar(64)
AS
BEGIN		
	
	declare @Prg as int
	select @Prg=isnull(MAX(Prg),0)+1
	  from COMM_OrderElementPrices
	 where OrderID=@OrderID
	   and OrderElementNumber=@OrderElementNumber

	INSERT INTO [COMM_OrderElementPrices]
           ([OrderID],[OrderElementNumber],[Prg],
            [PriceListElementID],[PriceModifierRuleID],[VatRateID],
            [PriceBeforeVAT],[PriceWithVAT],
            [CreatedOnUtc],[CreatedBy],[ModifyOnUtc],[ModiefiedBy])
     VALUES
           (@OrderID,@OrderElementNumber,@Prg,
            @PriceListElementID,@PriceModifierRuleID,@VatRateID,
            @PriceBeforeVAT,@PriceWithVAT,
            @CreatedOnUtc,@CreatedBy,@CreatedOnUtc,@CreatedBy)
	
END



GO
COMMIT
GO
