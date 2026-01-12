USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentValidationRejections')
BEGIN

	CREATE TABLE ServiceCustomerDocumentValidationRejections(
		ServiceCustomerDocumentValidationRejectionId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL,
		[Description] NVARCHAR(150) NOT NULL,
	CONSTRAINT [PK_ServiceCustomerDocumentValidationRejections] PRIMARY KEY (ServiceCustomerDocumentValidationRejectionId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'Unreadable')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (1, 'Unreadable', 'Unreadable document')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'PartiallyScanned')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (2, 'PartiallyScanned', 'Partially scanned document')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'Inconsistent')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (3, 'Inconsistent', 'Inconsistent document data')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'Incongruent')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (4, 'Incongruent', 'Incongruent type of document')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'Expired')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (5, 'Expired', 'Document expired')




