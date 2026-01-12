USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentConservationStatuses')
BEGIN

	CREATE TABLE ServiceCustomerDocumentConservationStatuses(
		ServiceCustomerDocumentConservationStatusId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentConservationStatuses] PRIMARY KEY (ServiceCustomerDocumentConservationStatusId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 1)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (1, 'NotReady')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'NotReady' WHERE ServiceCustomerDocumentConservationStatusId = 1
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 2)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (2, 'Ready')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'Ready' WHERE ServiceCustomerDocumentConservationStatusId = 2
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 3)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (3, 'InProgress')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'InProgress' WHERE ServiceCustomerDocumentConservationStatusId = 3
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 4)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (4, 'PreserveFailed')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'PreserveFailed' WHERE ServiceCustomerDocumentConservationStatusId = 4
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 5)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (5, 'Preserved')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'Preserved' WHERE ServiceCustomerDocumentConservationStatusId = 5
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 6)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (6, 'Rejected')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'Rejected' WHERE ServiceCustomerDocumentConservationStatusId = 6
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 7)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (7, 'RejectionFailed')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'RejectionFailed' WHERE ServiceCustomerDocumentConservationStatusId = 7
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentConservationStatuses WHERE ServiceCustomerDocumentConservationStatusId = 8)
	BEGIN
		INSERT INTO ServiceCustomerDocumentConservationStatuses(ServiceCustomerDocumentConservationStatusId, [Name])
		VALUES (8, 'Cancelled')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentConservationStatuses SET [Name] = 'Cancelled' WHERE ServiceCustomerDocumentConservationStatusId = 8
	END



