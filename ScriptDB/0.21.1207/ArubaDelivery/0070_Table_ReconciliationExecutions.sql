USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceReconciliationExecutions') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceReconciliationExecutions
	(
		PassiveInvoiceReconciliationExecutionId INT NOT NULL IDENTITY(1, 1),
		PassiveInvoiceId INT NOT NULL,
		ExecutionStatusId INT NOT NULL DEFAULT 1,

		StartDate DATETIME NULL,
		EndDate DATETIME NULL,
		ExitCode INT NULL,
		ExitDescription VARCHAR(100) NULL,

		CreatedOnUtc DATETIME NOT NULL DEFAULT GETUTCDATE(),
		CreatedByUser VARCHAR(50) NOT NULL,
		CancelledOnUtc DATETIME NULL,
		CancelledByUser VARCHAR(50) NULL,

		CONSTRAINT PK_PassiveInvoiceReconciliationExecutions PRIMARY KEY CLUSTERED (PassiveInvoiceReconciliationExecutionId ASC),
		CONSTRAINT FK_PassiveInvoiceReconciliationExecutions_PassiveInvoiceId FOREIGN KEY (PassiveInvoiceId) REFERENCES PassiveInvoices(PassiveInvoiceId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceReconciliationExecutions_ExecutionStatusId FOREIGN KEY (ExecutionStatusId) REFERENCES PassiveInvoiceReconciliationExecutionStatuses(PassiveInvoiceReconciliationExecutionStatusId) ON UPDATE NO ACTION ON DELETE NO ACTION,
	) ON [PRIMARY];

	ALTER TABLE dbo.PassiveInvoices
		ADD CONSTRAINT FK_PassiveInvoices_LastReconciliationExecutionId FOREIGN KEY (LastReconciliationExecutionId) REFERENCES PassiveInvoiceReconciliationExecutions(PassiveInvoiceReconciliationExecutionId) ON UPDATE NO ACTION ON DELETE NO ACTION;

END
GO