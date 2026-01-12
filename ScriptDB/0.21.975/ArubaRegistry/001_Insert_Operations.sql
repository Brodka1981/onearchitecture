use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetStopGoSummary')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetStopGoSummary')

GO