USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocument

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'ServiceCustomerDocumentConservationStatusId')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD ServiceCustomerDocumentConservationStatusId INT NULL	

	ALTER TABLE ServiceCustomerDocuments WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocuments_ServiceCustomerDocumentConservationStatuses FOREIGN KEY(ServiceCustomerDocumentConservationStatusId)
	REFERENCES ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId)

	ALTER TABLE ServiceCustomerDocuments CHECK CONSTRAINT FK_ServiceCustomerDocuments_ServiceCustomerDocumentConservationStatuses
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'ConservationStatusUpdatedDateOnUtc')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD ConservationStatusUpdatedDateOnUtc DATETIME NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'PdvId')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD PdvId VARCHAR(255) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'PdaId')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD PdaId VARCHAR(255) NULL
END