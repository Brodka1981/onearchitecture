use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetFiberServiceVoiceCallHistory')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetFiberServiceVoiceCallHistory')

GO