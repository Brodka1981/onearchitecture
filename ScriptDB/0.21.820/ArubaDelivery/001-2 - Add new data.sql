USE [ArubaDelivery]
GO

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'LineRenewNotPaidOperatorNotification')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (47, 'LineRenewNotPaidOperatorNotification', 'OLO', 'Service Renewal')