USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoices') AND name = N'FiberServiceVoiceProvisioningStatusId')
BEGIN
	ALTER TABLE FiberServiceVoices ADD FiberServiceVoiceProvisioningStatusId INT NULL;
	ALTER TABLE FiberServiceVoices ADD NumberPortabilityId VARCHAR(20) NULL;
	ALTER TABLE FiberServiceVoices ADD CustomerDocumentId INT NULL;

	ALTER TABLE FiberServiceVoices ADD CONSTRAINT FK_FiberServiceVoices_FiberServiceVoiceProvisioningStatusId FOREIGN KEY (FiberServiceVoiceProvisioningStatusId) REFERENCES FiberServiceVoiceProvisioningStatuses(FiberServiceVoiceProvisioningStatusId);
	ALTER TABLE FiberServiceVoices ADD CONSTRAINT FK_FiberServiceVoices_CustomerDocumentId FOREIGN KEY (CustomerDocumentId) REFERENCES ServiceCustomerDocuments(ServiceCustomerDocumentId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoices') AND name = N'AssignedPhoneNumber')
BEGIN
	ALTER TABLE FiberServiceVoices ADD AssignedPhoneNumber VARCHAR(50) NULL;
END
GO
