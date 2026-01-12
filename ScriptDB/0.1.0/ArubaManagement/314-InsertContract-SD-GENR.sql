 SET XACT_ABORT ON
	BEGIN TRANSACTION

		DECLARE @ProductContractID int

		if not exists (select * from LEGL_Contracts where ContractCode = 'SD-GENR' and CompanyID = 1 and Version = 1)
		begin

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts]([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy])
		VALUES ('SD-GENR', 1, 1, getutcdate(), 'system')

		end

		if not exists (select * from [LEGL_ProductContracts] where ProductFamilyID = 4 and ProductID is null and ArticleID is null and RelativeIndex = 0 and IsMandatory = 1 and IsPreselected = 1 and IsLinkOnly = 0 and AvailableOptions = 2)
		begin

		--insert ProductContract
		INSERT INTO [dbo].[LEGL_ProductContracts]
		(ProductFamilyID, ProductID, ArticleID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CratedOnUtc, CreatedBy, AvailableOptions)
		VALUES (4, null, null, 0, 1, 1, 0, getutcdate(), 'system', 2)	
		
		SELECT @ProductContractID = scope_identity()

		if not exists (select * from [dbo].[LEGL_ProductContractRelations] where ContractCode = 'SD-GENR' and CompanyID = 1 and Version = 1 and ProductContractID= @ProductContractID)
		begin
	
		--insert relation Contract-ProductContract
		INSERT INTO [dbo].[LEGL_ProductContractRelations] (ContractCode, CompanyID, Version, ProductContractID)
		VALUES ('SD-GENR', 1, 1, @ProductContractID)

		end
		end

		if exists (select * from SYST_Languages where IsoCode = 'IT')
		begin

		DECLARE @IT_LanguageID int
		SELECT @IT_LanguageID = (SELECT [LanguageID] FROM [dbo].[SYST_Languages] WHERE IsoCode = 'IT')

		if not exists (select * from LEGL_ContractContents where ContractCode = 'SD-GENR' and CompanyID = 1 and Version = 1 and LanguageID= @IT_LanguageID)
		begin

		INSERT INTO [dbo].[LEGL_ContractContents] (ContractCode, CompanyID, [Version], LanguageID, [Text], DownloadUrl)
		VALUES ('SD-GENR',1,1,@IT_LanguageID,'Ai sensi e per gli effetti di cui agli artt. 1341 e 1342 cod. civ. si approvano espressamente i seguenti articoli: 1) Definizioni; 4) Perfezionamento del Contratto; 5) Attivazione ed erogazione del Servizio; 6) Durata del Contratto e rinnovo; 7) Corrispettivi,  modalità e termini di pagamento, garanzie; 8) Ritardato o mancato pagamento; 9) Obblighi e limitazioni di responsabilità di Aruba; 10) Obblighi e diritti del Cliente; 11) Assistenza e manutenzione; 12) Disciplina e limitazioni delle Opzioni Managed; 13) Sospensione dei Servizi; 14) Recesso; 15) Clausola risolutiva espressa - risoluzione per inadempimento - condizioni risolutive; 16) Modifiche al Contratto e/o alle Policy Aruba; 17) Copyright e licenze; 18) Sicurezza delle informazioni; 19) Disposizioni finali; 21) Ultrattività; 23) Legge applicabile e foro competente',null)

		end
		end
	
	
	COMMIT TRANSACTION
	