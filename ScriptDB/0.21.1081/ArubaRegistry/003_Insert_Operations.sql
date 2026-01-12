use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceCreateRechargeOrder')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceCreateRechargeOrder')
	
GO