use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberServiceMonitoring' AND OperationName = 'GetRadiusEvents')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberServiceMonitoring', 'GetRadiusEvents')

GO