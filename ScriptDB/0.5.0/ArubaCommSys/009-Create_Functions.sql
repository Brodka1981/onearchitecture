USE [ArubaCommSys]
GO
/****** Object:  UserDefinedFunction [dbo].[GetProductsWithRules]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetProductsWithRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetProductsWithRules]
GO
/****** Object:  UserDefinedFunction [dbo].[CSVToTable]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CSVToTable]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[CSVToTable]
GO
/****** Object:  UserDefinedFunction [dbo].[fnSplitter]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[fnSplitter]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[fnSplitter]
GO
/****** Object:  UserDefinedFunction [dbo].[GetRemainingOrderAmount]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetRemainingOrderAmount]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetRemainingOrderAmount]
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSubcategoriesForProduct]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSubcategoriesForProduct]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetAllSubcategoriesForProduct]
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSubcategoriesTree]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSubcategoriesTree]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetAllSubcategoriesTree]
GO
/****** Object:  UserDefinedFunction [dbo].[GetLowPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetLowPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetLowPriorityRules]
GO
/****** Object:  UserDefinedFunction [dbo].[GetMediumPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetMediumPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetMediumPriorityRules]
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSupcategoriesForProduct]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSupcategoriesForProduct]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetAllSupcategoriesForProduct]
GO
/****** Object:  UserDefinedFunction [dbo].[GetHighPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetHighPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
DROP FUNCTION [dbo].[GetHighPriorityRules]
GO
/****** Object:  UserDefinedFunction [dbo].[GetHighPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetHighPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetHighPriorityRules]
(
	@ProductID INT,
	@CatalogRuleTypeID INT
)
RETURNS TABLE
AS
RETURN 
(
	SELECT CatalogRuleID 
		FROM dbo.COMM_CatalogRules 
		WHERE ProductBID = @ProductID 
			AND ProductAID IS NOT NULL 
			AND ProductCategoryAID IS NULL 
			AND ProductCategoryBID IS NULL
			AND CatalogRuleTypeID = @CatalogRuleTypeID
)

' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSupcategoriesForProduct]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSupcategoriesForProduct]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetAllSupcategoriesForProduct]
(
	@CategoryID NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CTE
	AS
	(
		SELECT ParentCategoryID AS CategoryID
		FROM [dbo].[COMM_ProductCategories]
		WHERE ProductCategoryID = @CategoryID
		UNION ALL
		SELECT PC.ParentCategoryID AS CategoryID
		FROM CTE
			JOIN [dbo].[COMM_ProductCategories] PC ON CTE.CategoryID = PC.ProductCategoryID AND PC.ParentCategoryID IS NOT NULL
	)
	SELECT CategoryID FROM CTE WHERE CategoryID IS NOT NULL
)
' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetMediumPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetMediumPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetMediumPriorityRules]
(
	@ProductID INT,
	@ProductCategoryID INT,
	@CatalogRuleTypeID INT
)
RETURNS TABLE
AS
RETURN 
(
	SELECT CatalogRuleID 
		FROM dbo.COMM_CatalogRules 
		WHERE NOT EXISTS(SELECT * FROM dbo.GetHighPriorityRules(@ProductID, @CatalogRuleTypeID)) 
			AND CatalogRuleTypeID = @CatalogRuleTypeID
			AND ((ProductAID IS NOT NULL 
				AND ProductBID IS NULL 
				AND ProductCategoryAID IS NULL 
				AND (ProductCategoryBID = @ProductCategoryID 
					OR ProductCategoryBID IN (SELECT CategoryID FROM [dbo].[GetAllSupcategoriesForProduct](@ProductCategoryID))))
			OR (ProductAID IS NULL 
				AND ProductBID = @ProductID 
				AND ProductCategoryAID IS NOT NULL 
				AND ProductCategoryBID IS NULL))
)

' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetLowPriorityRules]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetLowPriorityRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetLowPriorityRules]
(
	@ProductID INT,
	@ProductCategoryID INT,
	@CatalogRuleTypeID INT
)
RETURNS TABLE
AS
RETURN 
(
	SELECT CatalogRuleID 
		FROM dbo.COMM_CatalogRules 
		WHERE NOT EXISTS(SELECT * FROM dbo.GetMediumPriorityRules(@ProductID, @ProductCategoryID, @CatalogRuleTypeID) 
				UNION SELECT * FROM dbo.GetHighPriorityRules(@ProductID, @CatalogRuleTypeID)) 
			AND CatalogRuleTypeID = @CatalogRuleTypeID
			AND (ProductAID IS NULL 
				AND ProductBID IS NULL 
				AND ProductCategoryAID IS NOT NULL 
				AND (ProductCategoryBID = @ProductCategoryID 
					OR ProductCategoryBID IN (SELECT CategoryID FROM [dbo].[GetAllSupcategoriesForProduct](@ProductCategoryID))))
)

' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSubcategoriesTree]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSubcategoriesTree]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetAllSubcategoriesTree]
(
	@CategoryID NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CategoryTree (ProductCategoryID,ProductCategoryCode, ParentCategoryID, Level, Name) as 
	(
	   SELECT ProductCategoryID,ProductCategoryCode, ParentCategoryID, 0 as level, name
	   FROM COMM_ProductCategories
	   WHERE ProductCategoryID=@CategoryID

	   UNION ALL

	   SELECT c2.ProductCategoryID,c2.ProductCategoryCode, c2.ParentCategoryID, CategoryTree.level + 1, c2.name
	   FROM COMM_ProductCategories c2 INNER JOIN 
			CategoryTree ON c2.ParentCategoryID = CategoryTree.ProductCategoryID	    
	)
	SELECT ProductCategoryID FROM CategoryTree

)

' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetAllSubcategoriesForProduct]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAllSubcategoriesForProduct]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetAllSubcategoriesForProduct]
(
	@CategoryID NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN 
(
	WITH CTE
	AS
	(
		SELECT ProductCategoryID
		FROM [dbo].[COMM_ProductCategories]
		WHERE ParentCategoryID = @CategoryID
		UNION ALL
		SELECT PC.ProductCategoryID
		FROM CTE
			JOIN [dbo].[COMM_ProductCategories] PC ON CTE.ProductCategoryID = PC.ParentCategoryID
	)
	SELECT ProductCategoryID FROM CTE
)
' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetRemainingOrderAmount]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetRemainingOrderAmount]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'CREATE FUNCTION [dbo].[GetRemainingOrderAmount]
(
@OrderID int
)
RETURNS decimal(18,2) 
AS
BEGIN
	

		declare @PrevActualAmt decimal(18,2)
		declare @OrderTotal decimal(18,2)
		declare @RemainingPayment decimal(18,2)

		select @PrevActualAmt = sum(amount +[ActiveRebate] -[PassiveRebate]) --as PreviousActualAmount
		from COMM_PaymentOrders
		where [OrderID] = @OrderID
		
		select @OrderTotal = [TotalPriceWithVat]
		from [dbo].[COMM_Orders]
		where [OrderID] = @OrderID
		
		
		set @RemainingPayment = isnull(@OrderTotal,0) - isnull(@PrevActualAmt,0)
		
		return @RemainingPayment
		
END
' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[fnSplitter]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[fnSplitter]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'CREATE Function [dbo].[fnSplitter] (
	@IDs Varchar(max),
	@Separator Varchar(20) )  
Returns @Tbl_IDs Table  (ID varchar(255))  As  

Begin 
 -- Append comma
 Set @IDs =  @IDs + @Separator
 -- Indexes to keep the position of searching
 Declare @Pos1 Int
 Declare @pos2 Int
 
 -- Start from first character 
 Set @Pos1=1
 Set @Pos2=1

 While @Pos1<Len(@IDs)
 Begin
  Set @Pos1 = CharIndex(@Separator,@IDs,@Pos1)
  Insert @Tbl_IDs Select  Cast(Substring(@IDs,@Pos2,@Pos1-@Pos2) As varchar)
  -- Go to next non comma character
  Set @Pos2=@Pos1+1
  -- Search from the next charcater
  Set @Pos1 = @Pos1+1
 End 
 Return
End' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[CSVToTable]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CSVToTable]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[CSVToTable] (@InStr VARCHAR(MAX))
RETURNS @TempTab TABLE
   (id int not null)
AS
BEGIN
    ;-- Ensure input ends with comma
	SET @InStr = REPLACE(@InStr + '','', '',,'', '','')
	DECLARE @SP INT
DECLARE @VALUE VARCHAR(1000)
WHILE PATINDEX(''%,%'', @INSTR ) <> 0 
BEGIN
   SELECT  @SP = PATINDEX(''%,%'',@INSTR)
   SELECT  @VALUE = LEFT(@INSTR , @SP - 1)
   SELECT  @INSTR = STUFF(@INSTR, 1, @SP, '''')
   INSERT INTO @TempTab(id) VALUES (@VALUE)
END
	RETURN
END

' 
END
GO
/****** Object:  UserDefinedFunction [dbo].[GetProductsWithRules]    Script Date: 11/05/2014 16:24:38 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetProductsWithRules]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))
BEGIN
execute dbo.sp_executesql @statement = N'
CREATE FUNCTION [dbo].[GetProductsWithRules]
(
	@ProductID INT,
	@ProductCategoryID INT,
	@CatalogRuleTypeID INT
)
RETURNS TABLE
AS
RETURN 
(
	SELECT
		P.ProductID,
		P.ProductCode,
		P.ProductName,
		P.DisplayName,
		P.SellerSubjectID,
		P.VatRateID,
		V.Rate,
		P.ProductCategoryID,
		C.ProductCategoryCode,
		C.Name AS ProductCategoryName,
		P.MinQuantity,
		P.MaxQuantity,
		P.CatalogRuleID
	FROM
		(SELECT
			P.ProductID,
			P.ProductCode,
			P.Name AS ProductName,
			P.DisplayName,
			P.SellerSubjectID,
			P.ProductCategoryID,
			P.VatRateID,
			R.MinQuantity,
			R.MaxQuantity,
			R.CatalogRuleID
		FROM
			dbo.COMM_Products AS P
			LEFT JOIN dbo.COMM_CatalogRules AS R ON R.CatalogRuleTypeID = @CatalogRuleTypeID
				AND (R.ProductCategoryAID IN (SELECT CategoryID FROM [dbo].[GetAllSupcategoriesForProduct](P.ProductCategoryID)))
		UNION
		SELECT
			P.ProductID,
			P.ProductCode,
			P.Name AS ProductName,
			P.DisplayName,
			P.SellerSubjectID,
			P.ProductCategoryID,
			P.VatRateID,
			R.MinQuantity,
			R.MaxQuantity,
			R.CatalogRuleID
		FROM
			dbo.COMM_Products AS P
			LEFT JOIN dbo.COMM_CatalogRules AS R ON R.CatalogRuleTypeID = @CatalogRuleTypeID
				AND (P.ProductID = R.ProductAID OR P.ProductCategoryID = R.ProductCategoryAID)) AS P
		LEFT JOIN dbo.COMM_ProductCategories AS C ON P.ProductCategoryID = C.ProductCategoryID
		INNER JOIN dbo.COMM_VatRate AS V ON P.VatRateID = V.VatRateID
	WHERE
		P.ProductID != @ProductID
		AND (P.CatalogRuleID IN (SELECT * FROM dbo.GetHighPriorityRules(@ProductID, @CatalogRuleTypeID))
		OR P.CatalogRuleID IN (SELECT * FROM dbo.GetMediumPriorityRules(@ProductID, @ProductCategoryID, @CatalogRuleTypeID))
		OR P.CatalogRuleID IN (SELECT * FROM dbo.GetLowPriorityRules(@ProductID, @ProductCategoryID, @CatalogRuleTypeID)))
)
' 
END
GO
