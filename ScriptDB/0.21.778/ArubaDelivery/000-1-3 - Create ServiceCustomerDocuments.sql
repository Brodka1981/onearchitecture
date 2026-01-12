USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentFile')
BEGIN
	DROP TABLE ServiceCustomerDocumentFile
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocument')
BEGIN
	DROP TABLE ServiceCustomerDocument
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocuments')
BEGIN

	CREATE TABLE ServiceCustomerDocuments(
		ServiceCustomerDocumentId INT IDENTITY(1,1) NOT NULL,
		ServiceCustomerDocumentStatusId INT NOT NULL,
		ServiceCustomerDocumentTypeId INT NOT NULL,
		LoginId INT NOT NULL,	
		IdentityDocumentNumber NVARCHAR(150) NOT NULL,
		IssuingBody NVARCHAR(255) NOT NULL,
		IssueDate NVARCHAR(150) NOT NULL,
		ExpirationDateOnUtc datetime NOT NULL,
		UploadIPAddress NVARCHAR(150) NOT NULL,
		RejectionId INT,

	CONSTRAINT [PK_ServiceCustomerDocument] PRIMARY KEY CLUSTERED (ServiceCustomerDocumentId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE ServiceCustomerDocuments WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocument_ServiceCustomerDocumentStatuses FOREIGN KEY(ServiceCustomerDocumentStatusId)
	REFERENCES ServiceCustomerDocumentStatuses(ServiceCustomerDocumentStatusId)

	ALTER TABLE ServiceCustomerDocuments CHECK CONSTRAINT FK_ServiceCustomerDocument_ServiceCustomerDocumentStatuses

	ALTER TABLE ServiceCustomerDocuments WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocument_ServiceCustomerDocumentTypes FOREIGN KEY(ServiceCustomerDocumentTypeId)
	REFERENCES ServiceCustomerDocumentTypes(ServiceCustomerDocumentTypeId)

	ALTER TABLE ServiceCustomerDocuments CHECK CONSTRAINT FK_ServiceCustomerDocument_ServiceCustomerDocumentTypes

END