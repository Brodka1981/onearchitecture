use ArubaCommSys
GO


/* =========================================================== Windows Server ====================================================== */

/* Windows Server 2008 R2 Standard 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 24.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW1')
END

/* Windows Server 2008 R2 Datacenter 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 144.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW2')
END

/* Windows Server 2008 Standard 32bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW5'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 24.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW5')
END

/* Windows Server 2012 R2 Standard 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW3'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 24.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW3')
END

/* Windows Server 2012 R2 Datacenter 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW4'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 144.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSW4')
END

/* Windows Server 2016 Standard 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSC1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 3.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSC1')
END

/* Windows Server 2016 Datacenter 64bit */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSC2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 18.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSC2')
END


/* =========================================================== SQL ====================================================== */

/* SQL Server 2008 Web */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB4'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 5.50
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB4')
END

/* SQL Server 2008 R2 Workgroup */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB5'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 344.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB5')
END

/* SQL Server 2008 Standard */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB6'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 86.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB6')
END

/* SQL Server 2008 R2 Enterprise */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB7'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 300.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DB7')
END


/* SQL Server 2012 Web */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 5.50
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN1')
END

/* SQL Server 2012 Standard */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 86.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN2')
END

/* SQL Server 2012 Standard */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN3'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 300.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBN3')
END


/* SQL Server 2014 Web */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 5.50
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ1')
END

/* SQL Server 2014 Standard */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 86.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ2')
END

/* SQL Server 2014 Enterprise */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ3'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 300.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBQ3')
END


/* SQL Server 2016 Web */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 5.50
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS1')
END

/* SQL Server 2016 Standard */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 86.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS2')
END

/* SQL Server 2016 Enterprise */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS3'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 300.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'DBS3')
END


/* =========================================================== Windows Remote Desktop ====================================================== */


/* Windows Remote Desktop Services Licenses, 5 users */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL1'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 35.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL1')
END

/* Windows Remote Desktop Services Licenses, 10 users */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL2'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 70.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL2')
END

/* Windows Remote Desktop Services Licenses, 20 users */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL3'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 140.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL3')
END

/* Windows Remote Desktop Services Licenses, 50 users */
IF EXISTS (SELECT 1 FROM [COMM_PriceListElements] WHERE ProductId = (SELECT TOP 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL4'))
BEGIN
	UPDATE [COMM_PriceListElements]
	SET Price = 350.00
	WHERE ProductId = (SELECT Top 1 ProductId FROM [ArubaCommSys].[dbo].[COMM_Products] WHERE ProductCode = 'OSL4')
END
