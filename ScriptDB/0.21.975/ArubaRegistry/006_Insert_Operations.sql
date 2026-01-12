use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'ProgramStopGo')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'ProgramStopGo')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'DeleteStopGo')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'DeleteStopGo')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetStopGoBilled')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetStopGoBilled')

GO