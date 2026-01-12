USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocumentStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 5)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (5, 'Archived')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Archived' WHERE ServiceCustomerDocumentStatusId = 5
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 6)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (6, 'Deleted')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Deleted' WHERE ServiceCustomerDocumentStatusId = 6
	END

