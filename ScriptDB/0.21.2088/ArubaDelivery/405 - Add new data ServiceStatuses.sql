USE [ArubaDelivery]
GO


-- ServiceStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'Linked')
BEGIN
    INSERT INTO ServiceStatuses(ServiceStatusId, [Name])
    VALUES (29, 'Linked')
END