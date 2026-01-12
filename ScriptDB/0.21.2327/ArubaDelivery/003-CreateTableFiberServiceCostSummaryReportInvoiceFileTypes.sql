USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'FiberServiceCostSummaryReportInvoiceFileTypes')
BEGIN
    CREATE TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes](
	[FiberServiceCostSummaryReportInvoiceFileTypeId] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Description] [varchar](MAX) NOT NULL,
	[HeaderDescriptor] [nvarchar](MAX) NOT NULL,
	[FiberServiceProviderId] int NOT NULL,
		 CONSTRAINT [PK_FiberServiceCostSummaryReportInvoiceFileTypes] PRIMARY KEY CLUSTERED 
		(
			[FiberServiceCostSummaryReportInvoiceFileTypeId] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
		) ON [PRIMARY]
	
	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTypes_FiberServiceProviders] FOREIGN KEY([FiberServiceProviderId])
		REFERENCES [dbo].[FiberServiceProviders] ([FiberServiceProviderId])

	ALTER TABLE [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes] CHECK CONSTRAINT [FK_FiberServiceCostSummaryReportInvoiceFileTypes_FiberServiceProviders]

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (1
           ,'PreProvisioningKit'
           ,'PreProvisioning - KIT'
           ,N'Città Consegna;Codice Ordine Cliente;Codice Ordine OF;POP Consegna;Città Raccolta;POP Raccolta;SVLAN;ID Risorsa(KIT);Consegna;Banda;Oggetto di Fatturazione;Importo;Data Richiesta Ordine;Data Attivazione Servizio;Data da;Data a'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (2
           ,'OpenStreamEmptyInterventionActivation'
           ,'OpenStream - Interventi a vuoto in attivazione'
           ,N'Data intervento;Codice ordine OLO;Tipologia ordine;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (3
           ,'OpenStreamCdEmptyInterventionActivation'
           ,'OpenStream C&D - Interventi a vuoto in attivazione'
           ,N'Data intervento;Codice ordine OLO;Tipologia ordine;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (4
           ,'OpenStreamItaly1gEmptyInterventionActivation'
           ,'OpenStream Bando Italia 1G - Int a vuoto in attivazione'
           ,N'Data intervento;Codice ordine OLO;Tipologia ordine;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (5
           ,'OpenStreamAdditionalServices'
           ,'OpenStream - Servizi Aggiuntivi'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (6
           ,'OpenStreamCdAdditionalServices'
           ,'OpenStream C&D - Servizi Aggiuntivi'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

		INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (7
           ,'OpenStreamSale'
           ,'OpenStream - Vendita'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Richiesta Riscatto CPE;ID DDT;Data DDT;Numero Seriale;Oggetto di fatturazione;Importo (€);'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (8
           ,'OpenStreamCdSale'
           ,'OpenStream C&D - CPE'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Richiesta Riscatto CPE;ID DDT;Data DDT;Numero Seriale;Oggetto di fatturazione;Importo (€);'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (9
           ,'OpenStreamItaly1gSale'
           ,'OpenStream Bando Italia 1G - CPE'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Richiesta Riscatto CPE;ID DDT;Data DDT;Numero Seriale;Oggetto di fatturazione;Importo (€);'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (10
           ,'OpenStreamCpe'
           ,'OpenStream - CPE'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

		INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (11
           ,'OpenStreamCdCpe'
           ,'OpenStream C&D - CPE'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (12
           ,'OpenStreamItaly1gCpe'
           ,'OpenStream Bando Italia 1G - CPE'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (13
           ,'OpenStreamFtth'
           ,'OpenStream - FTTH'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (14
           ,'OpenStreamCdFtth'
           ,'OpenStream C&D - FTTH'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (15
           ,'OpenStreamItaly1gFtth'
           ,'OpenStream Bando Italia 1G - FTTH'
           ,N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (16
           ,'OpenStreamAssurance'
           ,'OpenStream - Assurance'
           ,N'Numero TT;Codice Comunicazione OLO;Oggetto di fatturazione;ID Risorsa;Data intervento;Tipologia intervento;Attività eseguita;Causale Chiusura;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (17
           ,'OpenStreamCdAssurance'
           ,'OpenStream C&D - Assurance'
           ,N'Numero TT;Codice Comunicazione OLO;Oggetto di fatturazione;ID Risorsa;Data intervento;Tipologia intervento;Attività eseguita;Causale Chiusura;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (18
           ,'OpenStreamItaly1gAssurance'
           ,'OpenStream Bando Italia 1G - Assurance'
           ,N'Numero TT;Codice Comunicazione OLO;Oggetto di fatturazione;ID Risorsa;Data intervento;Tipologia intervento;Attività eseguita;Causale Chiusura;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)

	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (19
           ,'OpenStreamAssuranceAdditionalServices'
           ,'OpenStream Assurance - servizi aggiuntivi '
           ,N'Numero TT;Codice Comunicazione OLO;Oggetto di fatturazione;ID Risorsa;Data intervento;Tipologia intervento;Attività eseguita;Causale Chiusura;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum'
		   ,1)


	INSERT INTO [dbo].[FiberServiceCostSummaryReportInvoiceFileTypes]
           ([FiberServiceCostSummaryReportInvoiceFileTypeId]
           ,[Name]
           ,[Description]
           ,[HeaderDescriptor]
		   ,[FiberServiceProviderId])
     VALUES
           (20
           ,'Fastweb'
           ,'Fastweb'
           ,N'Numero Fattura;ID Logico;ID E2E;Codice Protocollo;Codice Riga Ordine;Codice Componente;C/O Sede;Sede A;Sede B;Sezione;Descrizione;Da;A;Tipologia Spesa;Importo;ID Macro Area;Descrizione Macro Area;Tipo Area;Numero Clienti extra MCC;Numero Clienti extra area LD;Data attivazione linea;ID Richiesta OLO'
		   ,2)
END