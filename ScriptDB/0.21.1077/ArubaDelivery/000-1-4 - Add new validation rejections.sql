USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEIncomplete')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (6, 'MISEIncomplete', 'Incomplete MISE documentation')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEIncorrect')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (7, 'MISEIncorrect', 'Incorrect MISE documentation')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEUnreadable')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (8, 'MISEUnreadable', 'MISE documentation not readable')






