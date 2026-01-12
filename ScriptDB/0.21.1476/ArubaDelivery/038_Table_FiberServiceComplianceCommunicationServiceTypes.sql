USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceComplianceCommunicationServiceTypes') AND type = N'U')
BEGIN

	CREATE TABLE dbo.FiberServiceComplianceCommunicationServiceTypes
	(
		FiberServiceComplianceCommunicationServiceTypeId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_FiberServiceComplianceCommunicationServiceTypes PRIMARY KEY CLUSTERED (FiberServiceComplianceCommunicationServiceTypeId ASC)
	)

	INSERT INTO dbo.FiberServiceComplianceCommunicationServiceTypes (FiberServiceComplianceCommunicationServiceTypeId, Name) VALUES
		(1, 'ADSL'),
		(2, 'Fibra')

END
GO
