USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ServiceCustomerDocumentMISEStatuses

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentMISEStatuses')
BEGIN

	CREATE TABLE ServiceCustomerDocumentMISEStatuses(
		ServiceCustomerDocumentMISEStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentMISEStatuses] PRIMARY KEY (ServiceCustomerDocumentMISEStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 1)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (1, 'Missing document')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Missing document' WHERE ServiceCustomerDocumentMISEStatusId = 1
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 2)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (2, 'Waiting for inspection')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Waiting for inspection' WHERE ServiceCustomerDocumentMISEStatusId = 2
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 3)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (3, 'Documents Uploaded')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Documents Uploaded' WHERE ServiceCustomerDocumentMISEStatusId = 3
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 4)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (4, 'Rejected')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Rejected' WHERE ServiceCustomerDocumentMISEStatusId = 4
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 5)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (5, 'Approved')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Approved' WHERE ServiceCustomerDocumentMISEStatusId = 5
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 6)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (6, 'Waiting for last documents')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Waiting for last documents' WHERE ServiceCustomerDocumentMISEStatusId = 6
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 7)
	BEGIN
		INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name])
		VALUES (7, 'Process completed')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentMISEStatuses SET [Name] = 'Process completed' WHERE ServiceCustomerDocumentMISEStatusId = 7
	END

-- ServiceCustomerDocuments

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocuments') AND [name] = 'ServiceCustomerDocumentMISEStatusId')
BEGIN
	ALTER TABLE ServiceCustomerDocuments ADD [ServiceCustomerDocumentMISEStatusId] INT default NULL
	
	ALTER TABLE ServiceCustomerDocuments WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocuments_ServiceCustomerDocumentMISEStatuses FOREIGN KEY(ServiceCustomerDocumentMISEStatusId)
	REFERENCES ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId)
END


