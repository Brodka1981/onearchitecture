USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunications') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceComplianceCommunications
	(
		FiberServiceComplianceCommunicationId INT NOT NULL IDENTITY(1, 1),
		FiberServiceComplianceCommunicationStatusId INT NOT NULL,
		Year INT NOT NULL,
		StartExecutionDateUtc DATETIME NULL,
		ErrorMessage VARCHAR(MAX) NULL,

		CONSTRAINT PK_FiberServiceComplianceCommunications PRIMARY KEY CLUSTERED (FiberServiceComplianceCommunicationId ASC),
		CONSTRAINT FK_FiberServiceComplianceCommunications_FiberServiceComplianceCommunicationStatuses FOREIGN KEY (FiberServiceComplianceCommunicationStatusId) REFERENCES FiberServiceComplianceCommunicationStatuses(FiberServiceComplianceCommunicationStatusId),
	)

END
GO
