SET XACT_ABORT ON
	BEGIN TRANSACTION

		DECLARE @WorkflowContractID int

		if not exists (select * from LEGL_Contracts where ContractCode = 'PRV-CONS' and CompanyID = 1 and Version = 1)
		begin

		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts] ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy]) 
		VALUES ('PRV-CONS', 1, 1, getutcdate(), 'system')

		end

		if not exists (select * from LEGL_WorkflowContracts where WorkflowID = 'customer-contracts' and StepID is null and RelativeIndex = 1 and IsMandatory = 0 and IsPreselected IS NULL and IsLinkOnly = 0 and AvailableOptions = 2)
		begin

		--insert WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContracts] (WorkflowID, StepID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CreatedOnUtc, CreatedBy, AvailableOptions)
		VALUES ('customer-contracts', null, 1, 0, null, 0, getutcdate(), 'system', 2)	
		
		SELECT @WorkflowContractID = scope_identity()

		if not exists (select * from LEGL_WorkflowContractRelations where ContractCode = 'PRV-CONS' and CompanyID = 1 and Version = 1 and WorkflowContractID= @WorkflowContractID)
		begin
	
		--insert relation Contract-WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContractRelations] (ContractCode, CompanyID, Version, WorkflowContractID)
		VALUES ('PRV-CONS', 1, 1, @WorkflowContractID)

		end
		end

		if exists (select * from SYST_Languages where IsoCode = 'IT')
		begin

		DECLARE @IT_LanguageID int
		SELECT @IT_LanguageID = (SELECT [LanguageID] FROM [dbo].[SYST_Languages] WHERE IsoCode = 'IT')

		if not exists (select * from LEGL_ContractContents where ContractCode = 'PRV-CONS' and CompanyID = 1 and Version = 1 and LanguageID= @IT_LanguageID)
		begin

		INSERT INTO [dbo].[LEGL_ContractContents] (ContractCode, CompanyID, [Version], LanguageID, [Text], DownloadUrl)
		VALUES ('PRV-CONS',1,1,@IT_LanguageID,'Letta l''<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> rilascio il consenso per ricevere comunicazioni pubblicitarie e promozionali sui servizi Aruba.it, usufruire di sconti, omaggi ed offerte esclusive.',
		'/content/docs/aruba_it_privacypolicy.pdf')
		
		end
		end

	COMMIT TRANSACTION
	

