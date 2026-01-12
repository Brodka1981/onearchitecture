USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.PassiveInvoiceCheckCriteriaParameters') AND type = N'U')
BEGIN
	CREATE TABLE dbo.PassiveInvoiceCheckCriteriaParameters
	(
		PassiveInvoiceCheckCriteriaParameterId INT NOT NULL,
		PassiveInvoiceCheckCriteriaId INT NOT NULL,
		PassiveInvoiceProviderId INT NOT NULL,
		PassiveInvoiceCheckCriteriaParameterTypeId INT NOT NULL,
		Name VARCHAR(100) NULL,
		Kind INT NULL,

		CONSTRAINT PK_PassiveInvoiceCheckCriteriaParameters PRIMARY KEY CLUSTERED (PassiveInvoiceCheckCriteriaParameterId ASC),
		CONSTRAINT FK_PassiveInvoiceCheckCriteriaParameters_PassiveInvoiceCheckCriteriaId FOREIGN KEY (PassiveInvoiceCheckCriteriaId) REFERENCES PassiveInvoiceCheckCriterias(PassiveInvoiceCheckCriteriaId) ON UPDATE CASCADE ON DELETE NO ACTION,
		CONSTRAINT FK_PassiveInvoiceCheckCriteriaParameters_PassiveInvoiceProviderId FOREIGN KEY (PassiveInvoiceProviderId) REFERENCES PassiveInvoiceProviders(PassiveInvoiceProviderId) ON UPDATE CASCADE ON DELETE NO ACTION,
	) ON [PRIMARY]

	DECLARE @ProviderOpenFiber INT = 1;
	DECLARE @ProviderFastWeb INT = 2;
	DECLARE @ProviderMessageNet INT = 3;

	DECLARE @TypeUndefined INT = 0;
	DECLARE @TypeTypology INT = 1;
	DECLARE @TypeAdditionalService INT = 2;

	DECLARE @KindDropdown INT = 1;
	DECLARE @KindCheckbox INT = 2;

	INSERT INTO PassiveInvoiceCheckCriteriaParameters (PassiveInvoiceCheckCriteriaParameterId, PassiveInvoiceCheckCriteriaId, PassiveInvoiceProviderId, PassiveInvoiceCheckCriteriaParameterTypeId, Name, Kind) VALUES
		(1, 1, @ProviderOpenFiber, @TypeUndefined, NULL, NULL),
		(2, 1, @ProviderFastWeb, @TypeUndefined, NULL, NULL),
		(3, 1, @ProviderMessageNet, @TypeUndefined, NULL, NULL),
		(4, 2, @ProviderOpenFiber, @TypeTypology, 'Tipologia', @KindDropdown),
		(5, 2, @ProviderFastWeb, @TypeTypology, 'Tipologia', @KindDropdown),
		(6, 2, @ProviderMessageNet, @TypeTypology, 'Tipologia', @KindDropdown),
		(7, 3, @ProviderOpenFiber, @TypeAdditionalService, 'Servizi aggiuntivi', @KindCheckbox),
		(8, 3, @ProviderFastWeb, @TypeAdditionalService, 'Servizi aggiuntivi', @KindCheckbox),
		(9, 3, @ProviderMessageNet, @TypeAdditionalService, 'Servizi aggiuntivi', @KindCheckbox),
		(10, 4, @ProviderOpenFiber, @TypeTypology, 'Tipologia', @KindDropdown),
		(11, 4, @ProviderFastWeb, @TypeTypology, 'Tipologia', @KindDropdown),
		(12, 4, @ProviderMessageNet, @TypeTypology, 'Tipologia', @KindDropdown);
END
GO
