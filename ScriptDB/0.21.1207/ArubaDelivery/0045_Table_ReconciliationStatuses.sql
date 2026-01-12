USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceReconciliationStatuses') AND type = N'U')
BEGIN

	CREATE TABLE dbo.PassiveInvoiceReconciliationStatuses
	(
		PassiveInvoiceReconciliationStatusId INT NOT NULL,
		[Name] VARCHAR(100) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceReconciliationStatuses PRIMARY KEY CLUSTERED (PassiveInvoiceReconciliationStatusId ASC),
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceReconciliationStatuses (PassiveInvoiceReconciliationStatusId, [Name]) VALUES
		(1, 'ToBeReconciliate'),
		(2, 'Reconciliating'),
		(3, 'Reconciliated'),
		(4, 'NotReconciliated');

END
GO