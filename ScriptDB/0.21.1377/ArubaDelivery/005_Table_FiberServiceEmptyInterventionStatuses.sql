USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceEmptyInterventionStatuses') AND type = N'U')
BEGIN
	CREATE TABLE dbo.FiberServiceEmptyInterventionStatuses
	(
        FiberServiceEmptyInterventionStatusId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,

		CONSTRAINT PK_FiberServiceEmptyInterventionStatuses PRIMARY KEY CLUSTERED (FiberServiceEmptyInterventionStatusId ASC)
    ) ON [PRIMARY]

	INSERT INTO dbo.FiberServiceEmptyInterventionStatuses (FiberServiceEmptyInterventionStatusId, Name) VALUES
		(1, 'NotHandled'),
		(2, 'ToBeVerified'),
		(3, 'WaitingNotification'),
		(4, 'Valid'),
		(5, 'InDispute'),
		(6, 'Disputed'),
		(7, 'NotBillable');
END
GO
