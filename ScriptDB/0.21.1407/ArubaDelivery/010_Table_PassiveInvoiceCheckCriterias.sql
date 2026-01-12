USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceCheckCriterias') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceCheckCriterias
	(
		PassiveInvoiceCheckCriteriaId INT NOT NULL,
		Name VARCHAR(100) NOT NULL,
		Description VARCHAR(150) NOT NULL,
		IsImplicit BIT NOT NULL DEFAULT(0),
		CheckerClassName VARCHAR(200) NULL,

		CONSTRAINT PK_PassiveInvoiceCheckCriterias PRIMARY KEY CLUSTERED (PassiveInvoiceCheckCriteriaId ASC)
	) ON [PRIMARY]

	INSERT INTO dbo.PassiveInvoiceCheckCriterias (PassiveInvoiceCheckCriteriaId, Name, Description, IsImplicit, CheckerClassName) VALUES
		(1, 'Verifica esistenza della linea dati/voce', 'Esiste la risorsa sui sistemi Aruba per la quale viene richiesto il pagamento in fattura?', 1, NULL),
		(2, 'Verifica tipologia provisioning per la linea dati/voce', 'La risorsa in fattura è associata ad una nuova linea o ad una migrazione?', 0, 'Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers.ActivationTypeChecker'),
		(3, 'Verifica servizio aggiuntivo associato sui sistemi Aruba', 'Per la voce in fattura è associato sui sistemi Aruba il corretto servizio aggiuntivo al servizio principale?', 0, 'Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers.AdditionalServiceChecker'),
		(4, 'Verifica Work Order completato associato a tipologia voce', 'È presente sui sistemi Aruba un ordine di lavoro corrispondente ad una tipologia di voce in fattura?', 0, 'Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Checkers.WorkOrderChecker');
END
GO
