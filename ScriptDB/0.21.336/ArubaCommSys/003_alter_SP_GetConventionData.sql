USE [ArubaCommSys]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetConventionData')
    DROP PROCEDURE dbo.[GetConventionData]
GO
CREATE PROCEDURE [dbo].[GetConventionData]
(
    @ConventionCode VARCHAR(50),
    @ConventionValidityDate DATETIME,
    @errorDesc NVARCHAR(MAX) OUT,
    @returnValue INT OUT
)
AS
BEGIN

SET NOCOUNT ON

    SELECT C.[ConventionID]
        ,C.[ConventionCode]
        ,C.[Description]
        ,C.[ActivatedOnUtc]
        ,C.[ExpiresOnUtc]    
        ,P.PriceListID
		,pl.PriceListCode
        ,PL.ProductCategoryID
        ,PC.ProductCategoryCode
		,C.ConventionTypeID
		,CT.Description AS ConventionTypeDescription
    FROM [ArubaCommSys].[dbo].[COMM_Conventions] C
    INNER JOIN COMM_ConventionPriceList P ON P.ConventionID = C.ConventionID
    INNER JOIN COMM_PriceLists PL ON PL.PriceListID = P.PriceListID
    inner join COMM_ProductCategories PC ON pc.ProductCategoryID = PL.ProductCategoryID
	inner join COMM_ConventionTypes CT ON C.ConventionTypeID = CT.ConventionTypeID
    WHERE (@ConventionCode IS NULL OR C.ConventionCode = @ConventionCode)
      AND (@ConventionValidityDate IS NULL OR @ConventionValidityDate BETWEEN C.ActivatedOnUtc AND C.ExpiresOnUtc) 


 SET @returnValue = 1

END

GO