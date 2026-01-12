USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentRelatedServices')
BEGIN

	CREATE TABLE ServiceCustomerDocumentRelatedServices(
		ServiceCustomerDocumentId INT NOT NULL,
		ServiceTypeId INT NOT NULL,
		ServiceId INT NOT NULL,
		Active BIT NOT NULL,
		UpdatedOnUtc DATETIME NOT NULL

	CONSTRAINT [PK_ServiceCustomerDocumentRelatedService] PRIMARY KEY CLUSTERED (ServiceCustomerDocumentId ASC, ServiceTypeId ASC, ServiceId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE ServiceCustomerDocumentRelatedServices WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentRelatedService_ServiceCustomerDocuments FOREIGN KEY(ServiceCustomerDocumentId)
	REFERENCES ServiceCustomerDocuments(ServiceCustomerDocumentId)

	ALTER TABLE ServiceCustomerDocumentRelatedServices CHECK CONSTRAINT FK_ServiceCustomerDocumentRelatedService_ServiceCustomerDocuments	

END

