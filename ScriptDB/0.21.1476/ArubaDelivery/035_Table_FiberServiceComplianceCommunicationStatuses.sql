USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunicationStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceComplianceCommunicationStatuses
	(
		FiberServiceComplianceCommunicationStatusId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_FiberServiceComplianceCommunicationStatuses PRIMARY KEY CLUSTERED (FiberServiceComplianceCommunicationStatusId ASC)
	)

	INSERT INTO dbo.FiberServiceComplianceCommunicationStatuses (FiberServiceComplianceCommunicationStatusId, Name) VALUES
		(1, 'NotSent'),
		(2, 'ToBeProcessed'),
		(3, 'Processed'),
		(4, 'ProcessedWithErrors'),
		(5, 'Sent'),
		(6, 'SentWithErrors')

END
GO
