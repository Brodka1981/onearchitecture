USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocuments

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'Name')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD [Name] NVARCHAR(255) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'Surname')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD [Surname] NVARCHAR(255) NULL
END

-- ServiceCustomerDocumentFiles

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocumentFiles') AND [name] = 'ServiceCustomerDocumentFileStatusId')
BEGIN
	ALTER TABLE ServiceCustomerDocumentFiles ADD [ServiceCustomerDocumentFileStatusId] INT NOT NULL default 1
	
	ALTER TABLE ServiceCustomerDocumentFiles WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentFile_ServiceCustomerDocumentFileStatuses FOREIGN KEY(ServiceCustomerDocumentFileStatusId)
	REFERENCES ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocumentFiles') AND [name] = 'ModifiedOnUtc')
BEGIN
	ALTER TABLE ServiceCustomerDocumentFiles ADD [ModifiedOnUtc] datetime NULL
END