use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceAddModules')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceAddModules')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceCreateMNUser')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceCreateMNUser')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceNPForceActivation')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceNPForceActivation')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceNPCancelActivation')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceNPCancelActivation')

-- IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceMNCallback')
-- 	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceMNCallback')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceStartDeactivation')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceStartDeactivation')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'CustomerDocument' AND OperationName = 'ValidateCustomerDocumentFile')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('CustomerDocument', 'ValidateCustomerDocumentFile')

GO
