USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceReconciliationExclusions') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceReconciliationExclusions
	(
		PassiveInvoiceReconciliationExclusionId INT NOT NULL,
		ShortName VARCHAR(5) NOT NULL,
		Description VARCHAR(150) NOT NULL,
		
		CONSTRAINT PK_PassiveInvoiceReconciliationExclusions PRIMARY KEY CLUSTERED (PassiveInvoiceReconciliationExclusionId ASC)
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceReconciliationExclusions (PassiveInvoiceReconciliationExclusionId, ShortName, Description) VALUES
		(1, 'R2', 'Verifica importo atteso della voce di spesa'),
		(2, 'R5', 'Verifica che la somma di tutti gli importi R2 corrisponda al totale fattura');
END
GO
