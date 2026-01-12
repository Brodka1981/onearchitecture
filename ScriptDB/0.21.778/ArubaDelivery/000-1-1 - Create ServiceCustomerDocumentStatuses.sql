USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentStatuses')
BEGIN

	CREATE TABLE ServiceCustomerDocumentStatuses(
		ServiceCustomerDocumentStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentStatuses] PRIMARY KEY (ServiceCustomerDocumentStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 1)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (1, 'Incomplete')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Incomplete' WHERE ServiceCustomerDocumentStatusId = 1
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 2)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (2, 'Waiting')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Waiting' WHERE ServiceCustomerDocumentStatusId = 2
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 3)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (3, 'Valid')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Valid' WHERE ServiceCustomerDocumentStatusId = 3
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentStatuses WHERE ServiceCustomerDocumentStatusId = 4)
	BEGIN
		INSERT INTO ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId, [Name])
		VALUES (4, 'Invalid')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentStatuses SET [Name] = 'Invalid' WHERE ServiceCustomerDocumentStatusId = 4
	END



