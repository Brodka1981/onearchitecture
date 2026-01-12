USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentFiles')
BEGIN

	CREATE TABLE ServiceCustomerDocumentFiles(
		ServiceCustomerDocumentFileId INT IDENTITY(1,1) NOT NULL,
		ServiceCustomerDocumentId INT NOT NULL,
		SourceFileName NVARCHAR(255) NOT NULL,
        RepositoryFileName NVARCHAR(255) NOT NULL		

	CONSTRAINT [PK_ServiceCustomerDocumentFile] PRIMARY KEY CLUSTERED (ServiceCustomerDocumentFileId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE ServiceCustomerDocumentFiles WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentFile_ServiceCustomerDocument FOREIGN KEY(ServiceCustomerDocumentId)
	REFERENCES ServiceCustomerDocuments(ServiceCustomerDocumentId)

	ALTER TABLE ServiceCustomerDocumentFiles CHECK CONSTRAINT FK_ServiceCustomerDocumentFile_ServiceCustomerDocument
	
END