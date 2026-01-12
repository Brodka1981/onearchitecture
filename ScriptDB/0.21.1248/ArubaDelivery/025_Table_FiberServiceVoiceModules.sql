USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoiceModules') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceVoiceModules
	(
		FiberServiceVoiceModuleId INT NOT NULL IDENTITY(1, 1),
		FiberServiceVoiceId INT NOT NULL,
		ServiceCustomerDocumentFileId INT NOT NULL,

		MessageNetDocumentId VARCHAR(20) NULL,
		IsReplaced BIT NOT NULL DEFAULT 0,
		RejectionReason VARCHAR(2000) NULL,

		CreatedOnUtc DATETIME NOT NULL DEFAULT (GETUTCDATE()),

		CONSTRAINT PK_FiberServiceVoiceModules PRIMARY KEY CLUSTERED (FiberServiceVoiceModuleId ASC),

		CONSTRAINT FK_FiberServiceVoiceModules_FiberServiceVoiceId FOREIGN KEY (FiberServiceVoiceId) REFERENCES FiberServiceVoices(FiberServiceAdditionalServiceId),
		CONSTRAINT FK_FiberServiceVoiceModules_ServiceCustomerDocumentFileId FOREIGN KEY (ServiceCustomerDocumentFileId) REFERENCES ServiceCustomerDocumentFiles(ServiceCustomerDocumentFileId)
	) ON [PRIMARY]


	INSERT INTO ServiceCustomerDocumentTypes(ServiceCustomerDocumentTypeId, [Name]) VALUES
		(4, 'Voice');

	INSERT INTO ServiceCustomerDocumentFileTypes(ServiceCustomerDocumentFileTypeId, [Name]) VALUES
		(4, 'Voice');

END
GO
