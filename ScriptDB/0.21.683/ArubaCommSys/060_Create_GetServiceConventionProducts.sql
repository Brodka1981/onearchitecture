USE [ArubaCommSys]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF 
 EXISTS (
    SELECT 1
    FROM SYS.objects
    WHERE name = 'GetServiceConventionProducts' and [type] = 'P'
     )
    OR
    EXISTS (
    SELECT 1
    FROM SYS.procedures
    WHERE name = 'GetServiceConventionProducts'
) 
BEGIN
    DROP PROCEDURE [dbo].[GetServiceConventionProducts]
END
GO

CREATE PROCEDURE [dbo].[GetServiceConventionProducts]
    (
    @ServiceCode VARCHAR(50),
    @ConventionCode VARCHAR(50),
    @ConventionValidityDate DATETIME,
    @errorDesc NVARCHAR(MAX) OUT,
    @returnValue INT OUT
)
AS
BEGIN

    SET NOCOUNT ON

    DECLARE @temp TABLE(
		ProductCategoryID INT NOT NULL,
		ProductID INT NOT NULL,
		ProductCode VARCHAR(50) NOT NULL,
		ActivatedOnUtc DATETIME,
        ExpiresOnUtc DATETIME
	);
			   			 
	INSERT INTO  @temp(ProductCategoryID, ProductID, ProductCode, ActivatedOnUtc, ExpiresOnUtc)
	SELECT PC.ProductCategoryID, P.ProductID, P.ProductCode, ActivatedOnUtc,ExpiresOnUtc
		FROM [ArubaCommSys].[dbo].[COMM_Conventions] C
			INNER JOIN COMM_ConventionPriceList CPL ON CPL.ConventionID = C.ConventionID
			INNER JOIN COMM_PriceLists PL ON PL.PriceListID = CPL.PriceListID
			JOIN COMM_PriceListElements PLE ON PLE.PriceListID = PL.PriceListID
			JOIN COMM_Products P ON P.ProductID = PLE.ProductID
			INNER JOIN COMM_ProductCategories PC ON pc.ProductCategoryID = P.ProductCategoryID
			WHERE ConventionCode = @ConventionCode
			AND (@ConventionValidityDate IS NULL OR @ConventionValidityDate BETWEEN C.ActivatedOnUtc AND C.ExpiresOnUtc);
		
	WITH CTE AS (
        SELECT ProductCategoryID, ParentCategoryID, ProductCategoryCode
        FROM COMM_ProductCategories
        WHERE ProductCategoryCode =  @ServiceCode
    UNION ALL
        SELECT t.ProductCategoryID, t.ParentCategoryID, t.ProductCategoryCode
        FROM COMM_ProductCategories t
        INNER JOIN CTE c ON t.ParentCategoryID = c.ProductCategoryID
    )
    SELECT T.ProductCategoryID, ProductID, ProductCode, ActivatedOnUtc, ExpiresOnUtc FROM CTE
	join @temp T ON T.ProductCategoryID = CTE.ProductCategoryID;

	SET @returnValue = 1

END
