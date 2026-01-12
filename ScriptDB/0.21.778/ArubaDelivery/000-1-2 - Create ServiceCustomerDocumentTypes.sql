USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentTypes')
BEGIN

	CREATE TABLE ServiceCustomerDocumentTypes(
		ServiceCustomerDocumentTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentTypes] PRIMARY KEY (ServiceCustomerDocumentTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentTypes WHERE [Name] = 'IdentityCard')
	INSERT INTO ServiceCustomerDocumentTypes(ServiceCustomerDocumentTypeId, [Name])
	VALUES (1, 'IdentityCard')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentTypes WHERE [Name] = 'Passport')
	INSERT INTO ServiceCustomerDocumentTypes(ServiceCustomerDocumentTypeId, [Name])
	VALUES (2, 'Passport')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentTypes WHERE [Name] = 'DrivingLicense')
	INSERT INTO ServiceCustomerDocumentTypes(ServiceCustomerDocumentTypeId, [Name])
	VALUES (3, 'DrivingLicense')
