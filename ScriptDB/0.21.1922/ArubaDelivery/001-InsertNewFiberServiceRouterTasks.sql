USE ArubaDelivery
GO

DELETE FROM dbo.FiberServiceRouterTasks WHERE FiberServiceRouterTaskCode = 'ForceSetupVoip';

INSERT INTO dbo.FiberServiceRouterTasks (FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName) VALUES
		('ForceSetupVoip', 'AVM', '*', 'PF_Voip_Dispatch_AVM_v1.0', 'Intranet_ForceSetupVoipReq'),
		('ForceSetupVoip', 'ZTE', 'H3140', 'PF_Voip_Dispatch_ZTE_H3140_v1.0', 'Intranet_ForceSetupVoipReq'),
		('ForceSetupVoip', 'ZTE', 'H3600', 'PF_Voip_Dispatch_ZTE_v1.0', 'Intranet_ForceSetupVoipReq'),
		('ForceSetupVoip', 'ZTE', 'H6645P', 'PF_Voip_Dispatch_ZTE_v1.0', 'Intranet_ForceSetupVoipReq');


