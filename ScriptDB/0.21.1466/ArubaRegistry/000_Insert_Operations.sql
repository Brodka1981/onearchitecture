USE [ArubaRegistry]
GO

--sostituire in ServiceName il nome del controller (senza evenutale suffisso 'controller') e in OperationName il nome dell'action
IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'GetFiberServiceRouterInfo')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'GetFiberServiceRouterInfo')
	
IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'FiberService' AND OperationName = 'FiberServiceRouterRunTask')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('FiberService', 'FiberServiceRouterRunTask')

-- così via per ogni action

GO