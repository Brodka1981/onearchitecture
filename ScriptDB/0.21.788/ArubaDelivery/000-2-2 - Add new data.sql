USE [ArubaDelivery]
GO

-- FiberServiceEventTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInO2oRequestSent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (48, 'MigrationInO2oRequestSent', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInO2oRequestFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (49, 'MigrationInO2oRequestFailed', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInWhsContactInitiated')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (50, 'MigrationInWhsContactInitiated', 'WHS', 'WHS_Event')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutSessionCheckRequested')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (51, 'MigrationOutSessionCheckRequested', 'WHS', 'WHS_Check_sessione')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutDacAcquired')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (52, 'MigrationOutDacAcquired', 'WHS', 'WHS_Msg_Donating')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutCompleted')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (53, 'MigrationOutCompleted', 'WHS', 'WHS_Msg_Donating')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutCompleteFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (54, 'MigrationOutCompleteFailed', 'WHS', 'WHS_Msg_Donating')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutCancelled')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (55, 'MigrationOutCancelled', 'WHS', 'WHS_Msg_Donating')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutSessionCheckPassed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (56, 'MigrationOutSessionCheckPassed', 'ARU', 'Don_Check_sessione')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutSessionCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (57, 'MigrationOutSessionCheckFailed', 'ARU', 'Don_Check_sessione')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutRequestReceived')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (58, 'MigrationOutRequestReceived', 'O2O', 'OLO2OLO NotifyOutgoingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutFormalCheckPassed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (59, 'MigrationOutFormalCheckPassed', 'O2O', 'OLO2OLO NotifyOutgoingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutFormalCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (60, 'MigrationOutFormalCheckFailed', 'O2O', 'OLO2OLO NotifyOutgoingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutManagementCheckPassed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (61, 'MigrationOutManagementCheckPassed', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationOutManagementCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (62, 'MigrationOutManagementCheckFailed', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInFormalCheckPassed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (63, 'MigrationInFormalCheckPassed', 'O2O', 'OLO2OLO NotifyIncomingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInFormalCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (64, 'MigrationInFormalCheckFailed', 'O2O', 'OLO2OLO NotifyIncomingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInManagementCheckPassed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (65, 'MigrationInManagementCheckPassed', 'O2O', 'OLO2OLO NotifyIncomingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInManagementCheckFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (66, 'MigrationInManagementCheckFailed', 'O2O', 'OLO2OLO NotifyIncomingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInCancelled')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (67, 'MigrationInCancelled', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'MigrationInCancelFailed')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (68, 'MigrationInCancelFailed', 'ARU', 'OLO2OLO API')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownMigrationInWhsEvent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (904, 'UnknownMigrationInWhsEvent', 'WHS', 'WHS_Event')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownMigrationOutWhsEvent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (905, 'UnknownMigrationOutWhsEvent', 'WHS', 'WHS_Msg_Donating')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownMigrationOutO2oEvent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (906, 'UnknownMigrationOutO2oEvent', 'O2O', 'OLO2OLO NotifyOutgoingMigrationEvent')

IF NOT EXISTS (SELECT 1 FROM FiberServiceEventTypes WHERE [Name] = 'UnknownMigrationInO2oEvent')
    INSERT INTO FiberServiceEventTypes(FiberServiceEventTypeId, [Name], [Source], Operation)
    VALUES (907, 'UnknownMigrationInO2oEvent', 'O2O', 'OLO2OLO NotifyIncomingMigrationEvent')


-- FiberServiceWorkOrderStatuses

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (25, 'MigrationInO2oNotStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (26, 'MigrationInO2oStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsVerifyRequested')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (27, 'MigrationOutWhsVerifyRequested')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsVerifyFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (28, 'MigrationOutWhsVerifyFailed')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsInProgress')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (29, 'MigrationOutWhsInProgress')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (30, 'MigrationOutWhsCompleted')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsCompleteFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (31, 'MigrationOutWhsCompleteFailed')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutWhsCancelled')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (32, 'MigrationOutWhsCancelled')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (33, 'MigrationOutO2oStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oFormalVerifyFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (34, 'MigrationOutO2oFormalVerifyFailed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oMgmtVerifyRequested')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (35, 'MigrationOutO2oMgmtVerifyRequested')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oMgmtVerifyNotPerformed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (36, 'MigrationOutO2oMgmtVerifyNotPerformed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oMgmtVerifyCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (37, 'MigrationOutO2oMgmtVerifyCompleted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oMgmtVerifyFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (38, 'MigrationOutO2oMgmtVerifyFailed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationOutO2oCancelled')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (39, 'MigrationOutO2oCancelled')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oFormalVerifyNotPerformed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (40, 'MigrationInO2oFormalVerifyNotPerformed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oFormalVerifyCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (41, 'MigrationInO2oFormalVerifyCompleted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oFormalVerifyFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (42, 'MigrationInO2oFormalVerifyFailed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oMgmtVerifyCompleted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (43, 'MigrationInO2oMgmtVerifyCompleted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oMgmtVerifyFailed')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (44, 'MigrationInO2oMgmtVerifyFailed')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInO2oCancelled')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (45, 'MigrationInO2oCancelled')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInWhsNotStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (46, 'MigrationInWhsNotStarted')

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderStatuses WHERE [Name] = 'MigrationInWhsStarted')
    INSERT INTO FiberServiceWorkOrderStatuses(FiberServiceWorkOrderStatusId, [Name])
    VALUES (47, 'MigrationInWhsStarted')


-- FiberServiceWorkOrderTypes

IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'MigrationInO2o')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (5, 'MigrationInO2o')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'MigrationOutO2o')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (6, 'MigrationOutO2o')
    
IF NOT EXISTS (SELECT 1 FROM FiberServiceWorkOrderTypes WHERE [Name] = 'MigrationOutWhs')
    INSERT INTO FiberServiceWorkOrderTypes(FiberServiceWorkOrderTypeId, [Name])
    VALUES (7, 'MigrationOutWhs')