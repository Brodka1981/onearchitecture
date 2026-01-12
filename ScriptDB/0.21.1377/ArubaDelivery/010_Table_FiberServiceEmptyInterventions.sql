USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.FiberServiceEmptyInterventions') AND type = N'U')
BEGIN
	CREATE TABLE dbo.FiberServiceEmptyInterventions
	(
        FiberServiceEmptyInterventionId INT NOT NULL IDENTITY(1, 1),
		FiberServiceWorkOrderId INT NOT NULL,
        Pin VARCHAR(10) NULL,
        FiberServiceEmptyInterventionStatusId INT NOT NULL,
        CreationDateUtc DATETIME NOT NULL,
        CreatedBy VARCHAR(50) NOT NULL,
        OperatorReason VARCHAR(1000) NOT NULL,
        FiberServiceOperationId INT NULL,
        OrderId INT NULL,
        OrderCreationDateUtc DATETIME NULL,

		CONSTRAINT PK_FiberServiceEmptyInterventions PRIMARY KEY CLUSTERED (FiberServiceEmptyInterventionId ASC),
		CONSTRAINT FK_FiberServiceEmptyInterventions_FiberServiceWorkOrderId FOREIGN KEY (FiberServiceWorkOrderId) REFERENCES FiberServiceWorkOrders(FiberServiceWorkOrderId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_FiberServiceEmptyInterventions_FiberServiceEmptyInterventionStatusId FOREIGN KEY (FiberServiceEmptyInterventionStatusId) REFERENCES FiberServiceEmptyInterventionStatuses(FiberServiceEmptyInterventionStatusId) ON UPDATE NO ACTION ON DELETE NO ACTION,
		CONSTRAINT FK_FiberServiceEmptyInterventions_FiberServiceOperationId FOREIGN KEY (FiberServiceOperationId) REFERENCES FiberServiceOperations(FiberServiceOperationId) ON UPDATE NO ACTION ON DELETE NO ACTION,
    ) ON [PRIMARY]
END
GO
