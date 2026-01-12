use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceRequestActivation')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceRequestActivation')

GO