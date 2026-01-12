USE [ArubaDelivery]
GO

-- ServiceCustomerDocumentFiles

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocumentFiles') AND [name] = 'ServiceCustomerDocumentValidationRejectionId')
BEGIN
	ALTER TABLE ServiceCustomerDocumentFiles ADD ServiceCustomerDocumentValidationRejectionId INT DEFAULT NULL
	
	ALTER TABLE ServiceCustomerDocumentFiles WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentFiles_ServiceCustomerDocumentValidationRejections FOREIGN KEY(ServiceCustomerDocumentValidationRejectionId)
	REFERENCES ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId)
END


-- ServiceCustomerDocumentLogs

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocumentLogs') AND [name] = N'Note')
BEGIN
 	ALTER TABLE ServiceCustomerDocumentLogs ADD [Note] VARCHAR(MAX) NULL	
END


-- FiberServiceExtraCostTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceExtraCostTypes') AND [name] = 'IsAccountable')
BEGIN
	ALTER TABLE FiberServiceExtraCostTypes ADD IsAccountable BIT NOT NULL DEFAULT 1
END


-- FiberServices

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServices') AND [name] = 'IsMiseProcessFinalized')
BEGIN
	ALTER TABLE FiberServices ADD IsMiseProcessFinalized BIT NULL
END


-- FiberServiceTypes

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'FiberServiceTypes') AND [name] = 'IsMise')
BEGIN
	ALTER TABLE FiberServiceTypes ADD IsMise BIT NOT NULL DEFAULT 0
END

-- ServiceCustomerDocumentValidationRejections

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISENotAllFieldsFilled')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (9, 'MISENotAllFieldsFilled', 'Not all fields have been filled in')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEAtecoInvalid')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (10, 'MISEAtecoInvalid', 'ATECO not present or invalid')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEBandInvalid')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (11, 'MISEBandInvalid', 'Invalid speed and / or guaranteed band values')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEMunicipalityNotAllowed')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (12, 'MISEMunicipalityNotAllowed', 'Invalid speed and / or guaranteed band values')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentValidationRejections WHERE [Name] = 'MISEVoucherNotAssignable')
	INSERT INTO ServiceCustomerDocumentValidationRejections(ServiceCustomerDocumentValidationRejectionId, [Name], [Description])
	VALUES (13, 'MISEVoucherNotAssignable', 'Voucher not assignable for this type of company / customer')