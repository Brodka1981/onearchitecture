use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceVoiceActivation')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceVoiceActivation')

GO