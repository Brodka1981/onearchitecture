USE [ArubaCommSys]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION

	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-50'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 3.45
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-50'
		)
	END

	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-100'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 6.7
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-100'
		)
	END

	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-250'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 16.25
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-250'
		)
	END
	
	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-500'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 31.50
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-500'
		)
	END

	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-1000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 59.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-1000'
		)
	END
	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-2000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 110.0
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-2000'
		)
	END
	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-5000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 245.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-5000'
		)
	END
	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-10000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 450.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-10000'
		)
	END
	
	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-25000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 975.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-25000'
		)
	END

	IF EXISTS (
			SELECT * 
			FROM [ArubaCommSys].[dbo].[COMM_PriceListElements] 
			WHERE ProductId = (
				SELECT ProductId 
				FROM [ArubaCommSys].[dbo].[COMM_Products]
				WHERE ProductCode LIKE 'SMS-50000'
			)
	)
	BEGIN
		UPDATE [ArubaCommSys].[dbo].[COMM_PriceListElements]
		SET Price = 1875.00
		WHERE ProductId = 
		(
			SELECT ProductId 
			FROM [ArubaCommSys].[dbo].[COMM_Products]
			WHERE ProductCode LIKE 'SMS-50000'
		)
	END
	

GO  
COMMIT
GO