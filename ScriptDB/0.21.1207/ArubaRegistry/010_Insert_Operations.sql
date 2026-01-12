use [ArubaRegistry]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetFilterData')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetFilterData')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetEntries')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetEntries')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CreateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'UpdateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'DeleteEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetMatchCriterias')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetMatchCriterias')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetMatchCriteria')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetMatchCriteria')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateMatchCriteria')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CreateMatchCriteria')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateMatchCriteria')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'UpdateMatchCriteria')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteMatchCriteria')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'DeleteMatchCriteria')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplates')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetTemplates')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplate')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetTemplate')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateTemplate')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CreateTemplate')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateTemplate')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'UpdateTemplate')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteTemplate')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'DeleteTemplate')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplateEntries')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetTemplateEntries')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetTemplateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetTemplateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateTemplateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CreateTemplateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateTemplateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'UpdateTemplateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteTemplateEntry')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'DeleteTemplateEntry')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoices')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetInvoices')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoice')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetInvoice')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CreateInvoice')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CreateInvoice')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'UpdateInvoice')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'UpdateInvoice')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'DeleteInvoice')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'DeleteInvoice')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'ValidateInvoiceFile')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'ValidateInvoiceFile')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoiceItems')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetInvoiceItems')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'GetInvoiceExecutions')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'GetInvoiceExecutions')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'EnqueueInvoiceReconciliationSchedule')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'EnqueueInvoiceReconciliationSchedule')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'CancelInvoiceReconciliationSchedule')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'CancelInvoiceReconciliationSchedule')

IF NOT EXISTS (SELECT * FROM [dbo].[Operations] WHERE ServiceName = 'PassiveInvoice' AND OperationName = 'ExportInvoiceItems')
	INSERT INTO Operations (ServiceName, OperationName) VALUES ('PassiveInvoice', 'ExportInvoiceItems')

GO