USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceRouterTasks') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceRouterTasks
	(
		FiberServiceRouterTaskCode VARCHAR(50) NOT NULL,
		FiberServiceRouterVendor VARCHAR(50) NOT NULL,
		FiberServiceRouterModel VARCHAR(50) NOT NULL,
		AcsTemplateName VARCHAR(200) NOT NULL,
		AcsTaskName VARCHAR(200) NOT NULL,

		CONSTRAINT PK_FiberServiceRouterTasks PRIMARY KEY CLUSTERED (FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel),
	) ON [PRIMARY]

	INSERT INTO dbo.FiberServiceRouterTasks (FiberServiceRouterTaskCode, FiberServiceRouterVendor, FiberServiceRouterModel, AcsTemplateName, AcsTaskName) VALUES
		('RebootDevice', 'AVM', '*', 'Aruba_RebootTask', 'Intranet_RebootReq'),
		('SetupVoip', 'AVM', '*', 'Aruba_Voip_Dispatch_AVM_v2.1 ', 'Intranet_VoipReconfigZTEReq'),
		('FactoryReset', 'AVM', '*', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq'),
		('ResetHttpPassword', 'AVM', '*', 'Aruba_RestoreDeviceHTTPPasswordTask_AVM', 'Intranet_AVMRestorePWDReq'),
		('SetupVoipCos0', 'AVM', '*', 'Aruba_Voip_Set_COS0_v2.0', 'Intranet_SetCosAVMReq'),
		('RefreshSession', 'AVM', '*', '', ''),
		('RebootDevice', 'ZTE', 'ZTE-H3140', 'Aruba_RebootTask', 'Intranet_RebootReq'),
		('SetupVoip', 'ZTE', 'ZTE-H3140', 'Aruba_Voip_Dispatch_ZTE-H3140_v2.1', 'Intranet_VoipReconfigZTEReq'),
		('FactoryReset', 'ZTE', 'ZTE-H3140', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq'),
		('RefreshSession', 'ZTE', 'ZTE-H3140', '', ''),
		('RebootDevice', 'ZTE', 'ZTE-H3600', 'Aruba_RebootTask', 'Intranet_RebootReq'),
		('SetupVoip', 'ZTE', 'ZTE-H3600', 'Aruba_Voip_Dispatch_ZTE-H3600_v1.0', 'Intranet_VoipReconfigZTEReq'),
		('FactoryReset', 'ZTE', 'ZTE-H3600', 'Aruba_FactoryResetTask', 'Intranet_FactoryResetReq'),
		('RefreshSession', 'ZTE', 'ZTE-H3600', '', '');

END
GO
