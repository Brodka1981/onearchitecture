USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'FactoryReset' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6645P')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('FactoryReset', 'ZTE', 'H6645P', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'FactoryReset' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6745')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('FactoryReset', 'ZTE', 'H6745', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'FactoryReset' AND FiberServiceRouterVendor = 'ADB' AND FiberServiceRouterModel = 'VD6722')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('FactoryReset', 'ADB', 'VD6722', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq')
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'ForceSetupVoip' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6745')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('ForceSetupVoip', 'ZTE', 'H6745', 'PF_Voip_Dispatch_ZTE_v1.0', 'Intranet_ForceSetupVoipReq')
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RebootDevice' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6645P')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RebootDevice', 'ZTE', 'H6645P', 'Aruba_RebootTask', 'Intranet_RebootReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RebootDevice' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6745')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RebootDevice', 'ZTE', 'H6745', 'Aruba_RebootTask', 'Intranet_RebootReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RebootDevice' AND FiberServiceRouterVendor = 'ADB' AND FiberServiceRouterModel = 'VD6722')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RebootDevice', 'ADB', 'VD6722', 'Aruba_RebootTask', 'Intranet_RebootReq')
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RefreshSession' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6645P')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RefreshSession', 'ZTE', 'H6645P', '', '')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RefreshSession' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6745')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RefreshSession', 'ZTE', 'H6745', '', '')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'RefreshSession' AND FiberServiceRouterVendor = 'ADB' AND FiberServiceRouterModel = 'VD6722')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('RefreshSession', 'ADB', 'VD6722', '', '')
END


IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'SetupVoip' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6645P')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('SetupVoip', 'ZTE', 'H6645P', 'Aruba_Voip_Dispatch_ZTE-H6645P_v1.0', 'Intranet_VoipReconfigZTEReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'SetupVoip' AND FiberServiceRouterVendor = 'ZTE' AND FiberServiceRouterModel = 'H6745')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('SetupVoip', 'ZTE', 'H6745', 'Aruba_Voip_Dispatch_ZTE-H6745_v1.0', 'Intranet_VoipReconfigZTEReq')
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'SetupVoip' AND FiberServiceRouterVendor = 'ADB' AND FiberServiceRouterModel = 'VD6722')
BEGIN
    INSERT INTO FiberServiceRouterTasks(FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName)
    VALUES ('SetupVoip', 'ADB', 'VD6722', 'Aruba_Voip_Dispatch_ADB-VD6722_v1.0', 'Intranet_VoipReconfigADBReq')
END
