USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT Top 1 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID IN (SELECT BaseConfigurationID FROM COMM_BaseConfigurations BC WHERE BC.MainProductCode='CLDPRV') and ProductID IN (SELECT ProductID FROM COMM_Products P WHERE P.ProductCode='CLDPRVGEA'))
BEGIN
	insert into  COMM_BaseConfigurationsProducts (baseconfigurationid,productid,quantity) values 
	((SELECT TOP 1 BaseConfigurationID FROM COMM_BaseConfigurations BC WHERE BC.MainProductCode='CLDPRV'),(SELECT ProductID FROM COMM_Products P WHERE P.ProductCode='CLDPRVGEA'),1)
END

IF EXISTS (SELECT Top 1 1 FROM COMM_BaseConfigurationsProducts WHERE BaseConfigurationID IN (SELECT BaseConfigurationID FROM COMM_BaseConfigurations BC WHERE BC.MainProductCode='CLDPRV') and ProductID IN (SELECT ProductID FROM COMM_Products P WHERE P.ProductCode='CLDPRVGES'))
BEGIN
	delete from COMM_BaseConfigurationsProducts where 
	COMM_BaseConfigurationsProducts.BaseConfigurationID IN (SELECT BaseConfigurationID FROM COMM_BaseConfigurations BC WHERE BC.MainProductCode='CLDPRV')
	AND 
	COMM_BaseConfigurationsProducts.ProductID IN (SELECT ProductID FROM COMM_Products P WHERE P.ProductCode='CLDPRVGES')
END

GO