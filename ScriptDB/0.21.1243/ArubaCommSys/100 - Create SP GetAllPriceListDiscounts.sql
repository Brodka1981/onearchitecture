USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetAllPriceListDiscounts')
    DROP PROCEDURE [dbo].[GetAllPriceListDiscounts]
GO

CREATE PROCEDURE [dbo].[GetAllPriceListDiscounts]
(
    @BrandCode VARCHAR(50),
    @PriceListCode VARCHAR(50)
)
AS
BEGIN

    SELECT 
        D.DiscountCode,
        B.BrandCode,
        PL.PriceListCode,
        P.ProductCode,
        PC.ProductCategoryCode,
        D.PricingTypeID,
        D.ProvisioningParameterName,
        D.ProvisioningParameterValueExpression,
        D.Context,
        D.Discount,
        D.DiscountRate,
        D.FromQuantity,
        D.ToQuantity,
        D.FromDuration,
        D.ToDuration,
        D.BehaviourType,
        PDiscount.ProductCode AS ProductCodeDiscount,
        D.ApplyDuration,
        D.ApplyQuantity,
        D.OrderIndex,
        D.ValidityBeginUtc,
        D.ValidityEndUtc,
        D.AddDuration,
        D.ApplyToOrder,
        D.RecurringApplicabilityDuration
    FROM COMM_Discounts D
    JOIN COMM_Brands B ON B.BrandId = D.BrandID
    JOIN COMM_PriceLists PL ON PL.PriceListId = D.PriceListId
    LEFT JOIN COMM_Products P ON P.ProductID = D.ProductID
    LEFT JOIN COMM_ProductCategories PC ON PC.ProductCategoryID = D.CategoryID
    LEFT JOIN COMM_Products PDiscount ON PDiscount.ProductID = D.ProductIdDiscount
    WHERE PL.PriceListCode = @PriceListCode
        AND B.BrandCode = @BrandCode
    ORDER BY OrderIndex

END