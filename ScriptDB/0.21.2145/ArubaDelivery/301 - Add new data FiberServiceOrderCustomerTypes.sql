USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceOrderCustomerTypes WHERE FiberServiceOrderCustomerTypeId = 4)
BEGIN
	INSERT INTO FiberServiceOrderCustomerTypes (FiberServiceOrderCustomerTypeId, [Name])
	VALUES (4, 'FondazioneUgoBordoni')
END
