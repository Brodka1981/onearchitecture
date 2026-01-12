USE [ArubaCommSys]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	/*declare @PriceListCode varchar(50) = 'Default2017_A'
	declare @PriceListId int
	select @PriceListId=PriceListID from [ArubaCommSys].[dbo].[COMM_PriceLists] where PriceListCode=@PriceListCode*/
	
	/* Windows 2012 Standard */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSW3'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 20.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSW3'
		)
		
	END
	
	/* Windows 2012 Datacenter */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSW4'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 135.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSW4'
		)
		
	END
	
	/* SQL Server 2012 Web */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBN1'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 5.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBN1'
		)
		
	END
	
	/* SQL Server 2012 Standard */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBN2'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 80.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBN2'
		)
		
	END
	
	/* SQL Server 2012 Enterprise */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBN3'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 300.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBN3'
		)
		
	END
	
	/* SQL Server 2014 Web */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBQ1'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 5.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBQ1'
		)
		
	END
	
	/* SQL Server 2014 Standard */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBQ2'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 80.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBQ2'
		)
		
	END
	
	/* SQL Server 2014 Enterpirse */
	IF EXISTS (
			SELECT 1
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBQ3'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 300.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBQ3'
		)
		
	END
	
	/* SQL Server 2016 Web */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBS1'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 5.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBS1'
		)
		
	END
	
	/* SQL Server 2016 Standard */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBS2'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 80.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBS2'
		)
		
	END
	
	/* SQL Server 2016 Enterprise */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'DBS3'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 300.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'DBS3'
		)
		
	END
	
	/* Windows Remote Desktop Services Licenses, 5 users */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSL1'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 27.50
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSL1'
		)
		
	END
	
	/* Windows Remote Desktop Services Licenses, 10 users */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSL2'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 55.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSL2'
		)
		
	END
	
	/* Windows Remote Desktop Services Licenses, 20 users */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSL3'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 110.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSL3'
		)
		
	END
	
	/* Windows Remote Desktop Services Licenses, 50 users */
	IF EXISTS (
			SELECT 1 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'OSL4'
			)
			
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 275.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'OSL4'
		)
		
	END
	
	
GO  
COMMIT
GO