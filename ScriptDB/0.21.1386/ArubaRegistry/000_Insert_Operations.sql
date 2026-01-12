USE [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceGetMetrics')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceGetMetrics')
	
IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceExportMetrics')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceExportMetrics')

GO