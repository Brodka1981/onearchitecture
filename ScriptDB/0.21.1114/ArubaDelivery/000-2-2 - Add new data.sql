USE [ArubaDelivery]
GO

-- ServiceCustomerDocumentLogEventTypes

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'UpdateDocument')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (8, 'UpdateDocument')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedMISEStatus')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (9, 'ChangedMISEStatus')


-- ServiceCustomerDocumentFileStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileStatuses WHERE [Name] = 'Invalid')
	INSERT INTO ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId, [Name])
	VALUES (5, 'Invalid')


-- ServiceCustomerDocumentFileTypes

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileTypes WHERE ServiceCustomerDocumentFileTypeId = 3)	
	INSERT INTO ServiceCustomerDocumentFileTypes(ServiceCustomerDocumentFileTypeId, [Name])
	VALUES (3, 'MISE-AttachmentB')