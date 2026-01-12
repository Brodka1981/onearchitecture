USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceVoiceProvisioningStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceVoiceProvisioningStatuses
	(
		FiberServiceVoiceProvisioningStatusId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,

		CONSTRAINT PK_FiberServiceVoiceProvisioningStatuses PRIMARY KEY CLUSTERED (FiberServiceVoiceProvisioningStatusId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.FiberServiceVoiceProvisioningStatuses (FiberServiceVoiceProvisioningStatusId, [Name]) VALUES
		(0, 'Waiting'),
		(1, 'Activating'),
		(2, 'ActivationSuccess'),
		(3, 'ActivationError'),
		(4, 'DocumentsValidating'),
		(5, 'DocumentsValid'),
		(6, 'DocumentsNotValid'),
		(7, 'ActivationCanceled'),
		(8, 'Deactivating'),
		(9, 'DeactivationSuccess'),
		(10, 'DeactivationError'),
		(99, 'ManualActivation');

END
GO
