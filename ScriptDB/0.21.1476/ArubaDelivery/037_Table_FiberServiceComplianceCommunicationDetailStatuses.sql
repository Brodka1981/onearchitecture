USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunicationDetailStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceComplianceCommunicationDetailStatuses
	(
		FiberServiceComplianceCommunicationDetailStatusId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_FiberServiceComplianceCommunicationDetailStatuses PRIMARY KEY CLUSTERED (FiberServiceComplianceCommunicationDetailStatusId ASC)
	)

	INSERT INTO dbo.FiberServiceComplianceCommunicationDetailStatuses (FiberServiceComplianceCommunicationDetailStatusId, Name) VALUES
		(1, 'NotSent'),
		(2, 'Sent'),
		(3, 'Error')

END
GO
