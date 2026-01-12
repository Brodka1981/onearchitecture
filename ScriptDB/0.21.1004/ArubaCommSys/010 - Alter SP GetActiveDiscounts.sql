USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetActiveDiscounts')
    DROP PROCEDURE [dbo].[GetActiveDiscounts]
GO

CREATE PROCEDURE [dbo].[GetActiveDiscounts]	
    @BrandCode VARCHAR(50),
    @PriceListCode VARCHAR(50)
AS
BEGIN

    SELECT 
        discount.DiscountCode
        ,discount.DiscountDescription
        ,brand.BrandCode
        ,priceList.PriceListCode
        ,product.ProductCode
        ,category.ProductCategoryCode
        ,discount.PricingTypeID
        ,discount.ProvisioningParameterName
        ,discount.ProvisioningParameterValueExpression
        ,discount.Context
        ,discount.Discount
        ,discount.DiscountRate
        ,discount.FromQuantity
        ,discount.ToQuantity
        ,discount.FromDuration
        ,discount.ToDuration
        ,discount.BehaviourType
        ,product_discount.ProductCode ProductCodeDiscount
        ,discount.ApplyDuration
        ,discount.ApplyQuantity
        ,discount.OrderIndex
        ,discount.ValidityBeginUtc
        ,discount.ValidityEndUtc
        ,discount.AddDuration
        ,discount.ApplyToOrder
        ,discount.RecurringApplicabilityDuration
    FROM [COMM_Discounts] discount
    inner join COMM_Brands brand on brand.BrandId = discount.BrandID
    inner join COMM_PriceLists priceList on priceList.PriceListId = discount.PriceListId
    left join COMM_Products product on product.ProductID = discount.ProductID
    left join COMM_ProductCategories category on category.ProductCategoryID = discount.CategoryID
    left join COMM_Products product_discount on product_discount.ProductID = discount.ProductIdDiscount
    where (discount.[ValidityEndUtc] is null or discount.[ValidityEndUtc] >= GETUTCDATE())
    and (discount.[ValidityBeginUtc] is null or discount.[ValidityBeginUtc] <= GETUTCDATE())
    and priceList.PriceListCode = @PriceListCode
    and brand.BrandCode = @BrandCode
    order by OrderIndex

END