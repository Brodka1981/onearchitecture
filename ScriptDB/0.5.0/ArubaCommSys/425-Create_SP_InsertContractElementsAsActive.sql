SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractElementsAsActive')
    DROP PROCEDURE dbo.[InsertContractElementsAsActive]
GO


CREATE PROCEDURE [dbo].[InsertContractElementsAsActive]
	@OrderCode varchar(64),
	@ElementNumber int,
	@ContractID int,
	@ParentContractElementID int	
AS
BEGIN
	DECLARE @contractElementID int

	INSERT INTO [dbo].[COMM_ContractElements]
           ([ContractID]
           ,[StatusID]
           ,[ActivatedOnUtc]
           ,[ExpiresOnUtc]
           ,[DeactivatedOnUtc]
           ,[ProductID]
           ,[Quantity]
           ,[ParentContractElementID]
	   ,[Description]
	   ,[ProductVariantID]
	   --,[IsManuallyProvisioned]
	   ,[IsProcessing]
	   --,[PeriodTypeID]
	   --,[Periods]
	   )
	SELECT @ContractID, 1, null, null, null, oe.ProductID, 
	       oe.Quantity, @ParentContractElementID, oe.[Description], oe.[ProductVariantID],
	       --1 /*IsManuallyProvisioned*/,
	       1 /*IsProcessing*/--,
	       --periodTypes.PeriodTypeID,oe.Periods	       
	  FROM [dbo].[COMM_OrderElements] oe inner join COMM_Orders o on o.OrderId = oe.OrderId
	       inner join (select OrderElementNumber,max(priceListEl.PeriodTypeID) PeriodTypeID
			     from COMM_PriceListElements priceListEl
			          inner join COMM_OrderElementPrices prices on priceListEl.PriceListElementID=prices.PriceListElementID
			          inner join COMM_Orders orders on prices.OrderID=orders.OrderID
			    where orders.OrderCode=@OrderCode
			    group by OrderElementNumber) periodTypes on periodTypes.OrderElementNumber=oe.ElementNumber
	 WHERE o.OrderCode = @OrderCode AND oe.ElementNumber = @ElementNumber

	SET @contractElementID = SCOPE_IDENTITY();
	
	SELECT 	@contractElementID;
END





GO
COMMIT
GO
