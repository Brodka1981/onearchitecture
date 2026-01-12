/*IF OBJECT_ID('tempdb..#MyVar') IS NOT NULL DROP TABLE #MyVar
CREATE TABLE #MyVar(ID int IDENTITY(1,1), ProductCode varchar(50))
DECLARE @I INT, @counter INT, @ProductVariantCode varchar(50)
SET @I = 1
SET @counter = 0


INSERT INTO #MyVar(ProductCode)
SELECT ProductCode FROM COMM_Products
where Name LIKE 'dominio.%'

WHILE @I <= (Select Count(*) from #MyVar)
BEGIN

	SET @ProductVariantCode = UPPER(REPLACE(RIGHT((SELECT DisplayName FROM COMM_Products WHERE ProductCode = (SELECT ProductCode FROM #MyVar WHERE ID = @I)), LEN((SELECT DisplayName FROM COMM_Products WHERE ProductCode = (SELECT ProductCode FROM #MyVar WHERE ID = @I))) - 1), '.', '-'))
	
	IF NOT EXISTS(SELECT * FROM [dbo].[COMM_ProductVariant] WHERE [ProductVariantCode] = @ProductVariantCode AND [ProductCategoryID] = (SELECT [ProductCategoryID] FROM [dbo].[COMM_Products] WHERE ProductCode = (SELECT ProductCode FROM #MyVar WHERE ID = @I))) 
	BEGIN
		SET @counter = @counter + 1		
		INSERT INTO [dbo].[COMM_ProductVariant] ([ProductVariantCode], [ProductID], [Name], [DisplayName], [ProductCategoryID])
		SELECT @ProductVariantCode, ProductID, Name, DisplayName, ProductCategoryID FROM COMM_Products WHERE ProductCode = (SELECT ProductCode FROM #MyVar WHERE ID = @I)
	END
		
    SET @I = @I + 1
END
*/