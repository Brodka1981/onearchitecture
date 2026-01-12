USE [ArubaDelivery]
GO

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4ActivationRequested')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (69, 'StaticIpv4ActivationRequested', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4Activated')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (70, 'StaticIpv4Activated', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4ActivationFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (71, 'StaticIpv4ActivationFailed', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4DeactivationRequested')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (72, 'StaticIpv4DeactivationRequested', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4Deactivated')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (73, 'StaticIpv4Deactivated', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv4DeactivationFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (74, 'StaticIpv4DeactivationFailed', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6ActivationRequested')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (75, 'StaticIpv6ActivationRequested', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6Activated')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (76, 'StaticIpv6Activated', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6ActivationFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (77, 'StaticIpv6ActivationFailed', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6DeactivationRequested')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (78, 'StaticIpv6DeactivationRequested', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6Deactivated')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (79, 'StaticIpv6Deactivated', 'OLO', 'Static IP Provisioning', 0)
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'StaticIpv6DeactivationFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], [Operation], [IsExternalSource])
    VALUES (80, 'StaticIpv6DeactivationFailed', 'OLO', 'Static IP Provisioning', 0)


-- FiberServiceWorkOrderStatuses

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4ActivationNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (48, 'StaticIpv4ActivationNotStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4ActivationStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (49, 'StaticIpv4ActivationStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4ActivationCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (50, 'StaticIpv4ActivationCompleted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4DeactivationNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (51, 'StaticIpv4DeactivationNotStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4DeactivationStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (52, 'StaticIpv4DeactivationStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv4DeactivationCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (53, 'StaticIpv4DeactivationCompleted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6ActivationNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (54, 'StaticIpv6ActivationNotStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6ActivationStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (55, 'StaticIpv6ActivationStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6ActivationCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (56, 'StaticIpv6ActivationCompleted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6DeactivationNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (57, 'StaticIpv6DeactivationNotStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6DeactivationStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (58, 'StaticIpv6DeactivationStarted')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'StaticIpv6DeactivationCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (59, 'StaticIpv6DeactivationCompleted')


-- FiberServiceWorkOrderTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'StaticIpv4Activation')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (8, 'StaticIpv4Activation')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'StaticIpv4Deactivation')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (9, 'StaticIpv4Deactivation')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'StaticIpv6Activation')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (10, 'StaticIpv6Activation')
	
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'StaticIpv6Deactivation')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (11, 'StaticIpv6Deactivation')
	
	
-- ServiceStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceStatuses WHERE [Name] = 'ToBeDeactivated')
    INSERT INTO ServiceStatuses(ServiceStatusID, [Name])
    VALUES (22, 'ToBeDeactivated')
	
