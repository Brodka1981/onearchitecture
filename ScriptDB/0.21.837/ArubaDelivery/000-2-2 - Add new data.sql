USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ServiceCustomerDocumentLogEventTypes

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedConservationStatus')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (7, 'ChangedConservationStatus')

-- ServiceCustomerDocumentStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 7)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (7, 'Cancelled')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Cancelled' WHERE ServiceCustomerDocumentStatusId = 7
	END