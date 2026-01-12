USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentLogEventTypes')
BEGIN

	CREATE TABLE ServiceCustomerDocumentLogEventTypes(
		ServiceCustomerDocumentLogEventTypeId INT NOT NULL,
		[Name] NVARCHAR(50) NOT NULL
	CONSTRAINT [PK_ServiceCustomerDocumentLogsEventTypes] PRIMARY KEY (ServiceCustomerDocumentLogEventTypeId ASC))

END

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'InsertDocument')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (1, 'InsertDocument')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'UploadAttachment')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (2, 'UploadAttachment')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ViewedDocument')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (3, 'ViewedDocument')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ViewedAttachment')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (4, 'ViewedAttachment')

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentLogEventTypes WHERE [Name] = 'ChangedValidationStatus')
	INSERT INTO ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId, [Name])
	VALUES (5, 'ChangedValidationStatus')

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ServiceCustomerDocumentLogs')
BEGIN

	CREATE TABLE ServiceCustomerDocumentLogs(
		ServiceCustomerDocumentLogId INT IDENTITY(1,1) NOT NULL,
        ServiceCustomerDocumentId INT NOT NULL,
		ServiceCustomerDocumentLogEventTypeId INT NOT NULL,		
		Username NVARCHAR(150) NOT NULL,			
		EventDateOnUtc datetime NOT NULL,
		Description NVARCHAR(255),
		
	CONSTRAINT [PK_ServiceCustomerDocumentLog] PRIMARY KEY CLUSTERED (ServiceCustomerDocumentLogId ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]	

	ALTER TABLE ServiceCustomerDocumentLogs WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentLog_ServiceCustomerDocumentLogEventType FOREIGN KEY(ServiceCustomerDocumentLogEventTypeId)
    REFERENCES ServiceCustomerDocumentLogEventTypes(ServiceCustomerDocumentLogEventTypeId)

    ALTER TABLE ServiceCustomerDocumentLogs WITH CHECK ADD CONSTRAINT FK_ServiceCustomerDocumentLog_ServiceCustomerDocument FOREIGN KEY(ServiceCustomerDocumentId)
    REFERENCES ServiceCustomerDocuments(ServiceCustomerDocumentId)

END