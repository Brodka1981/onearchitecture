 SET XACT_ABORT ON
	BEGIN TRANSACTION
	
		DECLARE @WorkflowContractID int
	
		if not exists (select * from LEGL_Contracts where ContractCode = 'PRV-INFO' and CompanyID = 1 and Version = 1)
		begin
		
		--insert Contract
		INSERT INTO [dbo].[LEGL_Contracts] ([ContractCode], [CompanyID], [Version], [CreatedOnUtc], [CreatedBy]) 
		VALUES ('PRV-INFO', 1, 1, getutcdate(), 'system')
		
		end
		
		if exists (select * from LEGL_WorkflowContracts where WorkflowID = 'customer-contracts' and StepID is null and RelativeIndex = 0 and IsMandatory = 1 and IsPreselected = 0 and IsLinkOnly = 0 and AvailableOptions = 1)
		begin
			update LEGL_WorkflowContracts set AvailableOptions=1 where WorkflowID = 'customer-contracts' and StepID is null and RelativeIndex = 0 and IsMandatory = 1 and IsPreselected = 0 and IsLinkOnly = 0 and AvailableOptions = 1
		end
		else
		if not exists (select * from LEGL_WorkflowContracts where WorkflowID = 'customer-contracts' and StepID is null and RelativeIndex = 0 and IsMandatory = 1 and IsPreselected = 0 and IsLinkOnly = 0 and AvailableOptions = 1)
		begin
		
		--insert WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContracts] (WorkflowID, StepID, RelativeIndex, IsMandatory, IsPreselected, IsLinkOnly, CreatedOnUtc, CreatedBy, AvailableOptions)
		VALUES ('customer-contracts', null, 0, 1, 0, 0, getutcdate(), 'system', 1)
		
		SELECT @WorkflowContractID = scope_identity()
	
		if not exists (select * from LEGL_WorkflowContractRelations where ContractCode = 'PRV-INFO' and CompanyID = 1 and Version = 1 and WorkflowContractID= @WorkflowContractID)
		begin
	
		--insert relation Contract-WorkflowContract
		INSERT INTO [dbo].[LEGL_WorkflowContractRelations] (ContractCode, CompanyID, Version, WorkflowContractID)
		VALUES ('PRV-INFO', 1, 1, @WorkflowContractID)
		
		end
		end

		if exists (select * from SYST_Languages where IsoCode = 'IT')
		begin

		DECLARE @IT_LanguageID int
		SELECT @IT_LanguageID = (SELECT [LanguageID] FROM [dbo].[SYST_Languages] WHERE IsoCode = 'IT')

		if not exists (select * from LEGL_ContractContents where ContractCode = 'PRV-INFO' and CompanyID = 1 and Version = 1 and LanguageID= @IT_LanguageID)
		begin

		INSERT INTO [dbo].[LEGL_ContractContents] (ContractCode, CompanyID, [Version], LanguageID, [Text], DownloadUrl)
		VALUES ('PRV-INFO',1,1,@IT_LanguageID,'Cliccando su Conferma dichiaro di aver preso visione dell''
<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba S.p.A. ai sensi dell''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.',
		'/content/docs/aruba_it_privacypolicy.pdf')
		
		end		
		end
	
	
	COMMIT TRANSACTION