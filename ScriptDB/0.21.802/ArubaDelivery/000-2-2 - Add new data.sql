USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocumentLogEventTypes

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedFileStatus')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (6, 'ChangedFileStatus')
