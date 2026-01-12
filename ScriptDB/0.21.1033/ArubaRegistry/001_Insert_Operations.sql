use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetFiberServiceVoiceSummary')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetFiberServiceVoiceSummary')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'UpdateFiberServiceVoiceProvisioning')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'UpdateFiberServiceVoiceProvisioning')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceDeactivate')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceDeactivate')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceConfigureRouter')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceConfigureRouter')
	
GO