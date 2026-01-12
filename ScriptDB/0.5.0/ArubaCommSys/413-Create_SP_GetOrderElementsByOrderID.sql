SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderElementsByOrderID')
    DROP PROCEDURE dbo.[GetOrderElementsByOrderID]
GO

CREATE procedure [dbo].[GetOrderElementsByOrderID]	
    @OrderCode varchar(64)
as
Begin
		
	SELECT orderElements.ElementNumber, orderElements.ParentElementNumber, 
	       prod.ProductCode, prod.Name as ProductName, 
	       orderElements.Quantity, orderElements.Periods, 
	       null AS VatRate, 
	       orderElements.ContractID, orderElements.ContractElementID, orderElements.[Description], 
	       (SELECT ProductVariantCode FROM COMM_ProductVariant WHERE ProductVariantID = orderElements.[ProductVariantID]) AS ProductVariantCode,
	       priceListElements.PricingTypeID,
	       priceListElements.PeriodTypeID, prices.PriceBeforeVat, prices.PriceWithVat
	  FROM COMM_Orders orders
	       inner join COMM_OrderElements orderElements on orderElements.OrderID = orders.OrderID
	       inner join COMM_OrderElementPrices prices on prices.OrderID = orderElements.OrderID and prices.OrderElementNumber = orderElements.ElementNumber
	       inner join COMM_Products prod ON prod.ProductID = orderElements.ProductID	
	       left join COMM_PriceListElements priceListElements on priceListElements.PriceListElementID = prices.PriceListElementID
	       left join COMM_VatRate vatRate ON vatRate.VatRateID = prices.VatRateID
	 WHERE orders.OrderCode = @OrderCode
		  
end



GO
COMMIT
GO
