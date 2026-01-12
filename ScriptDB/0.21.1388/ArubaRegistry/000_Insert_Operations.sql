USE [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetCheckCriterias')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetCheckCriterias')
	
GO