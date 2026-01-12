USE [ArubaDelivery]
GO


-- ServiceStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'Provisioning')
BEGIN
    INSERT INTO ServiceStatuses(ServiceStatusId, [Name])
    VALUES (27, 'Provisioning')
END