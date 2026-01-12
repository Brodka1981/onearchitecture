USE ArubaDelivery
GO

SET XACT_ABORT ON
GO

DECLARE @serviceId_1 INT = (SELECT ServiceId FROM FiberServices WHERE OFServiceId = '9038005895796543532')
DECLARE @serviceId_2 INT = (SELECT ServiceId FROM FiberServices WHERE OFServiceId = '9038005895812127904')

DECLARE @staticIpv4ServiceTypeId INT = 2
DECLARE @staticIpv4ActiveStatusId INT = 2

BEGIN TRANSACTION

IF @serviceId_1 IS NOT NULL
BEGIN
	UPDATE FiberServiceIpAddresses 
	SET FiberServiceId = @serviceId_1 
	WHERE IpAddressTypeId = 1 AND IpAddress = '185.58.120.3/32'

	IF NOT EXISTS(SELECT 1 FROM FiberServiceAdditionalServices WHERE FiberServiceId = @serviceId_1 AND AdditionalServiceTypeId = @staticIpv4ServiceTypeId)
	BEGIN
		INSERT INTO FiberServiceAdditionalServices(FiberServiceId, AdditionalServiceTypeId, ServiceStatusId, ActivatedOnUtc, FirstBilledOnUtc)
		VALUES(@serviceId_1, @staticIpv4ServiceTypeId, @staticIpv4ActiveStatusId, '2021-06-07', '2021-06-07')

		UPDATE FiberServices
		SET StaticIpv4AdditionalServiceId = SCOPE_IDENTITY()
		WHERE ServiceId = @serviceId_1
	END
END

IF @serviceId_2 IS NOT NULL
BEGIN
	UPDATE FiberServiceIpAddresses 
	SET FiberServiceId = @serviceId_2
	WHERE IpAddressTypeId = 1 AND IpAddress = '185.58.120.2/32'

	IF NOT EXISTS(SELECT 1 FROM FiberServiceAdditionalServices WHERE FiberServiceId = @serviceId_2 AND AdditionalServiceTypeId = @staticIpv4ServiceTypeId)
	BEGIN
		INSERT INTO FiberServiceAdditionalServices(FiberServiceId, AdditionalServiceTypeId, ServiceStatusId, ActivatedOnUtc, FirstBilledOnUtc)
		VALUES(@serviceId_2, @staticIpv4ServiceTypeId, @staticIpv4ActiveStatusId, '2021-06-15', '2021-06-15')

		UPDATE FiberServices
		SET StaticIpv4AdditionalServiceId = SCOPE_IDENTITY()
		WHERE ServiceId = @serviceId_2
	END
END

IF @serviceId_1 IS NOT NULL AND @serviceId_2 IS NOT NULL --means: script is executed in production
BEGIN
	DELETE FROM FiberServiceIpAddresses WHERE IpAddressTypeId = 1 AND IpAddress = '185.58.120.0/32'
	DELETE FROM FiberServiceIpAddresses WHERE IpAddressTypeId = 1 AND IpAddress = '185.58.120.1/32'
	DELETE FROM FiberServiceIpAddresses WHERE IpAddressTypeId = 1 AND IpAddress = '185.58.120.4/32'
END

COMMIT
