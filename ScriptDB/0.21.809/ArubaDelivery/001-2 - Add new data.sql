USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationCodeAssigned')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (45, 'MigrationCodeAssigned', 'OLO', 'OLO2OLO Provisioning')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationCodeAssignFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (46, 'MigrationCodeAssignFailed', 'OLO', 'OLO2OLO Provisioning')