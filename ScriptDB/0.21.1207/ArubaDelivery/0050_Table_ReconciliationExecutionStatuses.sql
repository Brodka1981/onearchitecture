USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceReconciliationExecutionStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceReconciliationExecutionStatuses
	(
		PassiveInvoiceReconciliationExecutionStatusId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceReconciliationExecutionStatuses PRIMARY KEY CLUSTERED (PassiveInvoiceReconciliationExecutionStatusId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceReconciliationExecutionStatuses (PassiveInvoiceReconciliationExecutionStatusId, [Name]) VALUES
		(1, 'Scheduled'),
		(2, 'Cancelled'),
		(3, 'Running'),
		(4, 'Failed'),
		(5, 'Completed');

END
GO