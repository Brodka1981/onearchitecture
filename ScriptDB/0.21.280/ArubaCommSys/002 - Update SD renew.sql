USE [ArubaCommSys]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	/*declare @PriceListCode varchar(50) = 'Default'
	declare @PriceListId int
	select @PriceListId=PriceListID from [ArubaCommSys].[dbo].[COMM_PriceLists] where PriceListCode=@PriceListCode*/

	/* SQL Server 2008 R2 Web */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DB4'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 20.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DB4'
		)
		
	END
	
	/* SQL Server 2008 R2 Workgroup */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DB5'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 320.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DB5'
		)
		
	END

	/* SQL Server 2008 R2 Standard */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DB6'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 320.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DB6'
		)
		
	END
	
	/* SQL Server 2008 R2 Enterprise */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DB7'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 1200.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DB7'
		)
		
	END
	
	/*Windows Server 2008 R2 Standard 64bit*/
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSW1'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 20.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSW1'
		)
	END
	
	/* Windows Server 2008 Standard 32bit */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSW5'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 20.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSW5'
		)
	END
	
	/*Windows Server 2008 R2 Datacenter 64bit*/
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSW2'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 135.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSW2'
		)
	END

GO  
COMMIT
GO