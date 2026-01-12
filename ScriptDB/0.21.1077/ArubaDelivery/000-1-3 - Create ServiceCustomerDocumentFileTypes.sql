USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentFileTypes')
BEGIN

	CREATE TABLE ServiceCustomerDocumentFileTypes(
		ServiceCustomerDocumentFileTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentFileTypes] PRIMARY KEY (ServiceCustomerDocumentFileTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileTypes WHERE ServiceCustomerDocumentFileTypeId = 1)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileTypes(ServiceCustomerDocumentFileTypeId, [Name])
		VALUES (1, 'Identity')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileTypes SET [Name] = 'Identity' WHERE ServiceCustomerDocumentFileTypeId = 1
	END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentFileTypes WHERE ServiceCustomerDocumentFileTypeId = 2)
	BEGIN
		INSERT INTO ServiceCustomerDocumentFileTypes(ServiceCustomerDocumentFileTypeId, [Name])
		VALUES (2, 'MISE')
	END
ELSE
	BEGIN
		UPDATE ServiceCustomerDocumentFileTypes SET [Name] = 'MISE' WHERE ServiceCustomerDocumentFileTypeId = 2
	END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'ServiceCustomerDocumentFiles') AND [name] = 'ServiceCustomerDocumentFileTypeId')
BEGIN
	ALTER TABLE ServiceCustomerDocumentFiles ADD [ServiceCustomerDocumentFileTypeId] INT NOT NULL default 1
	
	ALTER TABLE ServiceCustomerDocumentFiles WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentFile_ServiceCustomerDocumentFileTypes FOREIGN KEY(ServiceCustomerDocumentFileTypeId)
	REFERENCES ServiceCustomerDocumentFileTypes(ServiceCustomerDocumentFileTypeId)
END

