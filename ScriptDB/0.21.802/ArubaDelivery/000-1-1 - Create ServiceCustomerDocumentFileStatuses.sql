USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentFileStatuses')
BEGIN

	CREATE TABLE ServiceCustomerDocumentFileStatuses(
		ServiceCustomerDocumentFileStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentFileStatuses] PRIMARY KEY (ServiceCustomerDocumentFileStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileStatuses WHERE ServiceCustomerDocumentFileStatusId = 1)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId, [Name])
		VALUES (1, 'Inserted')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileStatuses SET [Name] = 'Inserted' WHERE ServiceCustomerDocumentFileStatusId = 1
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileStatuses WHERE ServiceCustomerDocumentFileStatusId = 2)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId, [Name])
		VALUES (2, 'ToBeDeleted')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileStatuses SET [Name] = 'ToBeDeleted' WHERE ServiceCustomerDocumentFileStatusId = 2
	END


IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileStatuses WHERE ServiceCustomerDocumentFileStatusId = 3)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId, [Name])
		VALUES (3, 'Deleted')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileStatuses SET [Name] = 'Deleted' WHERE ServiceCustomerDocumentFileStatusId = 3
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileStatuses WHERE ServiceCustomerDocumentFileStatusId = 4)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileStatuses(ServiceCustomerDocumentFileStatusId, [Name])
		VALUES (4, 'Valid')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileStatuses SET [Name] = 'Valid' WHERE ServiceCustomerDocumentFileStatusId = 4
	END
