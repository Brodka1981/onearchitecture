USE [ArubaDelivery]
GO

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 1
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        1,
        'PreProvisioningKit',
        'PreProvisioning - KIT',
        NULL,
		1,
        'Canone Openstream',
        CAST(1 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 2
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        2,
        'OpenStreamEmptyInterventionActivation',
        'OpenStream - Interventi a vuoto in attivazione',
        N'Data intervento;Codice ordine OLO;Tipologia ordine;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 5
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        5,
        'OpenStreamAdditionalServices',
        'OpenStream - Servizi Aggiuntivi',
        N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 7
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        7,
        'OpenStreamSale',
        'OpenStream - Vendita',
        N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Richiesta Riscatto CPE;ID DDT;Data DDT;Numero Seriale;Oggetto di fatturazione;Importo (€)',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 10
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        10,
        'OpenStreamCpe',
        'OpenStream - CPE',
        N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 13
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        13,
        'OpenStreamFtth',
        'OpenStream - FTTH',
        N'Città;Codice Ordine Operatore;Codice ordine OF;ID Risorsa;Tipologia Servizio;Data Attivazione del Servizio;Data Attivazione voce di fatturazione;Data Cessazione voce di fatturazione;Data Cessazione del Servizio;Tipologia apparato;Vertical Operator;Oggetto di fatturazione;Tipo apparato;Promozione;Codice Progetto Speciale;Cluster Promozione;Quantità;Importo (€)',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 16
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        16,
        'OpenStreamAssurance',
        'OpenStream - Assurance',
        N'Numero TT;Codice Comunicazione OLO;Oggetto di fatturazione;ID Risorsa;Data intervento;Tipologia intervento;Attività eseguita;Causale Chiusura;Codice IAV;Descrizione IAV;PIN IAV;Contributo una tantum',
        1,
        NULL,
        CAST(0 AS BIT)
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = 20
)
BEGIN
    INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    (
        FiberServiceCostSummaryReportInvoiceFileTemplateId,
        Name,
        Description,
        HeaderDescriptor,
        FiberServiceProviderId,
        FixedAmountBillingObject,
        IsFixedAmountTemplate
    )
    VALUES
    (
        20,
        'Fastweb',
        'Fastweb',
        N'Numero Fattura;ID Logico;ID E2E;Codice Protocollo;Codice Riga Ordine;Codice Componente;C/O Sede;Sede A;Sede B;Sezione;Descrizione;Da;A;Tipologia Spesa;Importo;ID Macro Area;Descrizione Macro Area;Tipo Area;Numero Clienti extra MCC;Numero Clienti extra area LD;Data attivazione linea;ID Richiesta OLO',
        2,
        NULL,
        CAST(0 AS BIT)
    );
END;

DECLARE @PreProvisioningTemplateId INT =
(
    SELECT FiberServiceCostSummaryReportInvoiceFileTemplateId
    FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplates
    WHERE UPPER(Name) = 'PREPROVISIONINGKIT'
      AND FiberServiceProviderId = 1
);

IF @PreProvisioningTemplateId IS NOT NULL
BEGIN

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND UPPER(Name) = 'KITCOST'
    )
    BEGIN
        INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        (
            FiberServiceCostSummaryReportInvoiceFileTemplateId,
            Name,
			DisplayName,
            UnitAmount,
            RequiresCgnat,
            MaxMonthsFromActivation,
            SortOrder
        )
        VALUES
        (
            @PreProvisioningTemplateId,
            N'KitCost',
			N'Porta KIT',
            0.0530,
            NULL,
            NULL,
            10
        );
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND UPPER(Name) = 'INTERNETBANDWIDTHCOST'
    )
    BEGIN
        INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        (
            FiberServiceCostSummaryReportInvoiceFileTemplateId,
            Name,
            DisplayName,
            UnitAmount,
            RequiresCgnat,
            MaxMonthsFromActivation,
            SortOrder
        )
        VALUES
        (
            @PreProvisioningTemplateId,
            N'InternetBandwidthCost',
            N'Banda internet',
            0.4800,
            NULL,
            NULL,
            20
        );
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND UPPER(Name) = 'IPADDRESSCOST'
    )
    BEGIN
        INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        (
            FiberServiceCostSummaryReportInvoiceFileTemplateId,
            Name,
			DisplayName,
            UnitAmount,
            RequiresCgnat,
            MaxMonthsFromActivation,
            SortOrder
        )
        VALUES
        (
            @PreProvisioningTemplateId,
            N'IpAddressCost',
			N'Indirizzo IP Dinamico/Statico',
            1.4000,
            0,
            36,
            30
        );
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND UPPER(Name) = 'CGNATCOST'
    )
    BEGIN
        INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        (
            FiberServiceCostSummaryReportInvoiceFileTemplateId,
            Name,
			DisplayName,
            UnitAmount,
            RequiresCgnat,
            MaxMonthsFromActivation,
            SortOrder
        )
        VALUES
        (
            @PreProvisioningTemplateId,
            N'CgnatCost',
            N'Indirizzo IP CGNAT',
			0.0875,
            1,
            36,
            40
        );
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        WHERE FiberServiceCostSummaryReportInvoiceFileTemplateId = @PreProvisioningTemplateId
          AND UPPER(Name) = 'BNGLICENSECOST'
    )
    BEGIN
        INSERT INTO dbo.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItems
        (
            FiberServiceCostSummaryReportInvoiceFileTemplateId,
            Name,
			DisplayName,
            UnitAmount,
            RequiresCgnat,
            MaxMonthsFromActivation,
            SortOrder
        )
        VALUES
        (
            @PreProvisioningTemplateId,
            N'BngLicenseCost',
			N'Licenza BNG per Utente',
            0.1600,
            NULL,
            NULL,
            50
        );
    END;

END;
GO
