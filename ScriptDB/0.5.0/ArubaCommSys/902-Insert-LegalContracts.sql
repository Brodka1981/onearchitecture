set xact_abort on
begin tran

SET IDENTITY_INSERT [LEGL_Contracts] ON  
  
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 1)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (1, 'PEC-CON', 1)
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 2)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (2, 'PEC-VESS', 1)
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 3)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (3, 'PRV-CONS', 1)
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 4)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (4, 'PRV-INFO', 1)
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 5)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (5, 'SD-GENR', 1)
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_Contracts]  WHERE ContractID = 6)
	INSERT dbo.[LEGL_Contracts] (ContractID, ContractCode, CompanyID) VALUES (6, 'SD-VESS', 1)	

SET IDENTITY_INSERT [LEGL_Contracts] OFF   
 
 
SET IDENTITY_INSERT [LEGL_ContractContents] ON  
  
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 1)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (1 
           ,1 
           ,1
           ,'it'
           ,'Dichiaro di aver preso visione e di accettare le condizioni di contratti di seguito indicate:'
           ,'http://www.pec.it/documenti/CondizioniFornituraServiziESecurity_Vers_1_3.pdf')
           
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 2)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (2 
           ,2 
           ,1
           ,'it'
           ,'Dichiaro di aver preso specifica visione e di accettare espressamente le clausole di seguito indicate:'
           ,'http://www.pec.it/documenti/Doc2_ClausoleVessatorie.pdf')
 
 IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 3)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (3 
           ,3 
           ,1
           ,'it'
           ,'Letta l''<a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> rilascio il consenso per ricevere comunicazioni pubblicitarie e promozionali sui servizi Aruba.it, usufruire di sconti, omaggi ed offerte esclusive.'
           ,'/content/docs/aruba_it_privacypolicy.pdf')
           
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 4)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (4 
           ,4
           ,1
           ,'it'
           ,'Cliccando su Conferma dichiaro di aver preso visione dell''  <a href="{0}" target="_blank">Informativa relativa al trattamento dei dati</a> resa da Aruba S.p.A. ai sensi dell''Art. 13 D.lgs. 196/2003, di rilasciare il consenso al trattamento dei dati personali per le finalità ivi indicate e di essere consapevole che, in mancanza di rilascio del consenso a tale trattamento, potranno trovare applicazione le disposizioni indicate nella predetta Informativa.'
           ,'/content/docs/aruba_it_privacypolicy.pdf')
           
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 5)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (5 
           ,5 
           ,1
           ,'it'
           ,'Disposizioni di carattere generale  Le presenti Condizioni di fornitura, unitamente ai documenti alle stesse allegati ed indicati al successivo Art. 2, disciplinano, con l''ordine di prevalenza indicato in detto articolo, il rapporto contrattuale che si perfeziona tra Aruba S.p.a., con sede in Bibbiena Stazione (AR), Loc. Palazzetto 4, P.I. 01573850516 (anche "Aruba" o "Fornitore") ed il Cliente per la fornitura dei servizi di Data Center come di seguito descritti.     Indice degli articoli   1. Definizioni   2. Struttura del Contratto   3. Oggetto del Contratto   4. Perfezionamento del Contratto   5. Attivazione ed erogazione del Servizio   6. Durata del Contratto e rinnovo   7. Corrispettivi,  modalità e termini di pagamento, garanzie   8. Ritardato o mancato pagamento   9. Obblighi e limitazioni di responsabilità di Aruba   10. Obblighi e diritti del Cliente   11. Assistenza e manutenzione   12. Disciplina e limitazioni delle Opzioni Managed   13.Sospensione dei Servizi   14.Recesso   15.Clausola risolutiva espressa - risoluzione per inadempimento - condizioni risolutive   16.Modifiche al Contratto e/o alle Policy Aruba   17.Copyright e licenze   18.Sicurezza delle informazioni   19.Disposizioni finali   20.Reclami   21.Ultrattività   22.Trattamento dei dati personali   23.Legge applicabile e foro competente      1. Definizioni  Ove nominati nel Contratto i termini sotto riportati sono da intendersi con il seguente significato:  Modulo d''ordine: modulo elettronico disponibile al link http://serverdedicati.aruba.it/ che, interamente compilato on-line dal Cliente e dal medesimo inviato ovvero consegnato con altro mezzo ad Aruba previa sua sottoscrizione, costituendo proposta contrattuale, formalizza la richiesta di attivazione dei Servizi.    Condizioni: le presenti condizioni di fornitura dei servizi di Data Center;    Contratto: il complesso dei documenti indicati all''articolo 2;    Specifiche tecniche: le informazioni pubblicate alla pagina http://serverdedicati.aruba.it/ contenenti le caratteristiche tecniche dei Servizi;    Conferma di attivazione: l''insieme delle comunicazioni inviate a mezzo e-mail dal Fornitore al Cliente all''indirizzo di posta elettronica da questi indicato nel Modulo d''ordine con le quali si conferma l''avvenuta attivazione dei Servizi e sulle quali sono riportate le Credenziali di accesso ai medesimi;    Credenziali di accesso: username e password inviate da Aruba al Cliente con la Conferma di attivazione;    Policy di utilizzo dei servizi Aruba: il documento redatto dal Fornitore e pubblicato alla pagina http://serverdedicati.aruba.it/documentazione/ nel quale vengono indicate le norme comportamentali e i limiti di utilizzo del Servizio cui sono soggetti tutti i Clienti.     Service Level Agreement (anche "SLA"): il documento redatto dal Fornitore e pubblicato alla pagina http://serverdedicati.aruba.it/documentazione/ , nel quale vengono definiti i livelli di servizio e le penalità a carico dello stesso in caso di mancato raggiungimento dei livelli stabiliti.    Policy Privacy Aruba: il documento pubblicato alla pagina http://serverdedicati.aruba.it/documentazione/ documentazione che descrive le modalità di trattamento dei dati personali dei Clienti Aruba e contiene l''informativa ai sensi dell''Art. 13 del D.lgs. 196/2003.    Listino prezzi: il documento pubblicato alla pagina http://serverdedicati.aruba.it/ nel quale sono riportate tutte le caratteristiche economiche dei Servizi, o, in alternativa se del caso, il documento contenente tali caratteristiche inviato da Aruba al Cliente in caso di separato, specifico e diverso accordo tra le Parti.    Servizi: i servizi di Data Center forniti da Aruba che permettono al Cliente di collocare all''interno dei Data Center della stessa un server proprio o un server noleggiato dal medesimo presso Aruba.    24/7/365: acronimo utilizzato nel Contratto per indicare  la continuità dei Servizi  24 ore su 24, 7 giorni alla settimana, 365 giorni all''anno.    Opzioni Managed: le opzioni denominate "Managed" e "Full Managed" che, qualora selezionate dal Cliente nel Modulo d''ordine, permettono al medesimo di avvalersi di professionalità specializzate messe a disposizione da Aruba per la fornitura delle soluzioni definite nelle Specifiche  Tecniche.    Informazioni confidenziali: (i) le informazioni relative al Fornitore e dal medesimo ritenute o classificate come riservate e/o confidenziali di cui il Cliente abbia avuto conoscenza per qualsivoglia ragione legata all''applicazione del contratto e/o (ii) le informazioni relative al Fornitore che, per loro natura, contenuto o circostanza in cui vengono rivelate, normalmente verrebbero considerate tali. Al riguardo, a titolo esemplificativo e non esaustivo, informazioni confidenziali di Aruba sono tutte le prestazioni, le caratteristiche, le configurazioni e le informazioni tecniche del Servizio, i preventivi, le  relazioni di audit o di sicurezza, i piani di sviluppo del prodotto.    Infrastruttura: insieme delle apparecchiature di proprietà del Cliente o di proprietà del Fornitore, ospitato nei Data Center di Aruba.    Cliente:  la persona fisica o giuridica individuata nel Modulo d''ordine.    Parti: Aruba e il Cliente.    2. Struttura del Contratto  Il Contratto è costituito dai documenti appresso indicati:   1) Le Condizioni;   2) Il Modulo d''ordine;  3) Le Specifiche tecniche;  4) La Policy di utilizzo dei servizi Aruba;  5) Il Service Level Agreement;   6) La Policy privacy Aruba.   7) Il Listino prezzi    3. Oggetto del Contratto  Oggetto del Contratto è la fornitura al Cliente dei Servizi con le caratteristiche tecniche ed economiche, nella tipologia e con le modalità riportate nel Modulo d''ordine e nelle Specifiche tecniche dei Servizi stessi .  Qualsiasi prestazione ulteriore rispetto a quelle oggetto del Contratto potrà essere fornita, previo esame di fattibilità, su richiesta specifica del Cliente a condizioni, termini e corrispettivi da concordare.    4. Perfezionamento del Contratto  4.1 L''invio del Modulo d''ordine, unitamente all''avvenuto pagamento del corrispettivo, comporta l''integrale accettazione da parte del Cliente delle Condizioni e costituisce proposta contrattuale ai sensi dell''Art. 1326 cod. civ. nei confronti di Aruba la quale è libera di accettare o rifiutare detta proposta. In caso di accettazione, il Contratto si perfeziona con l''attivazione dei Servizi seguita dall''invio della Conferma di attivazione contenente le Credenziali di Accesso. Resta inteso, in ogni caso, che l''utilizzo dei Servizi da parte del Cliente attesta l''accettazione di tutte le condizioni contrattuali.  4.2 Il Cliente è responsabile della veridicità delle informazioni fornite e riconosce ad Aruba il diritto di assumere eventuali ulteriori informazioni ai fini dell''attivazione dei Servizi, nel rispetto della normativa vigente.  4.3 In difetto di accettazione della proposta inviata dal Cliente e, comunque, in qualsiasi caso di mancata attivazione dei Servizi, Aruba sarà tenuta esclusivamente a restituire quanto pagato anticipatamente dal Cliente. Resta inteso che su tale somma non saranno dovuti interessi od oneri di alcun genere. Il Cliente prende atto ed accetta di aver diritto esclusivamente alla restituzione del prezzo pagato e di non poter avanzare nei confronti di Aruba alcuna richiesta di indennizzo, di risarcimento del danno o pretesa di alcun genere per la mancata accettazione della proposta e comunque per la mancata attivazione dei Servizi. In caso di rifiuto della proposta Aruba non sarà tenuta a fornire alcun giustificativo in merito.  4.4. Il Cliente, inviando il Modulo d''ordine, prende atto ed accetta che conclude un contratto la cui sola versione valida ed efficace è quella in lingua italiana, mentre le altre versioni fornite da Aruba in una qualsiasi altra lingua straniera sono messe a sua disposizione esclusivamente a titolo di cortesia.    5. Attivazione ed erogazione del Servizio  5.1. I Servizi sono attivati nel rispetto dei tempi resi necessari dalla disponibilità delle risorse hardware e, comunque, nel più breve tempo possibile. Resta inteso che i termini per l''attivazione dei Servizi, eventualmente prospettati, devono considerarsi meramente indicativi. Il Cliente è tenuto ad eseguire le eventuali prestazioni poste a suo carico ai fini dell''attivazione dei Servizi (a titolo esemplificativo e non esaustivo, nel caso in cui il Cliente abbia ordinato il servizio di Housing, dovrà provvedere a propria cura e spese a consegnare ad Aruba il server da collocare all''interno del Data Center); eventuali ritardi dovuti all''inerzia del Cliente non saranno imputabili ad Aruba. In ogni caso, il Cliente sarà informato di eventuali ritardi nell''attivazione dei Servizi.  5.2 I Servizi vengono erogati fino alla scadenza del Contratto. All''approssimarsi della predetta data, Aruba a mero titolo di cortesia e quindi senza con ciò assumere alcuna obbligazione nei confronti del Cliente, si riserva di inviare al medesimo a mezzo e-mail avvisi di prossima scadenza dei Servizi.  5.3 Resta espressamente inteso che Aruba non controlla nè sorveglia i comportamenti o gli atti posti in essere dal Cliente attraverso l''Infrastruttura ovvero non controlla né sorveglia le informazioni e/o i dati e/o i contenuti immessi dal Cliente o da suoi incaricati e/o collaboratori nella Infrastruttura stessa; in ogni caso Aruba è e resta estranea alle attività che il Cliente effettua in piena autonomia accedendo da remoto via internet tramite le Credenziali di accesso all''Infrastruttura. In ogni caso il Cliente una volta avuto accesso ai Servizi è l''unico titolare, ai sensi del d.lgs. 196/03, del trattamento degli eventuali dati immessi e/o trattati in tale Infrastruttura per tutta la durata del Contratto e per i 30 (trenta) giorni successivi alla sua scadenza giusto quanto previsto al successivo Art. 6 comma 5.    6. Durata del Contratto e rinnovo  6.1 Il Contratto avrà una durata pari al periodo di tempo indicato nel Modulo d''ordine, con decorrenza dalla data della sua accettazione da parte di Aruba ai sensi del precedente Art. 4.  6.2 Prima della sua scadenza, Il Cliente potrà rinnovare il Contratto sulla base del Listino prezzi e delle altre condizioni contrattuali vigenti al momento del rinnovo.  6.3 Preferibilmente Il rinnovo dovrà essere perfezionato dal cliente almeno 15 (quindici) giorni prima della scadenza dei Servizi, mediante inoltro della relativa richiesta ed il pagamento, con le modalità ed i tempi di cui all''Art. 7, dell''importo previsto dal Listino prezzi in vigore al momento del rinnovo. Completata la procedura di rinnovo come sopra descritta, il Contratto si rinnoverà per il periodo di tempo indicato dal Cliente con decorrenza dal giorno successivo a quello di scadenza del Contratto rinnovato  6.4 Alla data di scadenza fissata per i Servizi prescelti, e comunque al termine del rapporto contrattuale a qualsiasi causa dovuto, il Contratto cesserà di avere efficacia, i Servizi saranno disattivati e le Parti saranno libere dalle reciproche obbligazioni. Per i primi sette giorni decorrenti dalla scadenza dei Servizi la loro erogazione verrà sospesa, salvo riprendere in caso di rinnovo. Se entro sette giorni dalla sospensione dei Servizi il Cliente non avrà provveduto a rinnovarli, tali Servizi  verranno disattivati.   6.5 Nel caso in cui le apparecchiature siano state noleggiate dal Cliente, i dati e/o informazioni e/o contenuti immessi e/o trattati dal Cliente nell''Infrastruttura saranno conservati per ulteriori trenta giorni esclusivamente a mero titolo di cortesia, senza che Aruba ne assuma l''obbligo e quindi esclusa qualsiasi sua responsabilità in caso di loro perdita o danneggiamento totale o parziale. Trascorso tale ulteriore periodo, in difetto di rinnovo, dati e/o informazioni e/o contenuti immessi e/o trattati dal Cliente' 
           ,null)
           
IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_ContractContents]  WHERE ContractID = 6)
  INSERT INTO [ArubaCommSys].[dbo].[LEGL_ContractContents]
           ([ContractContentID]
           ,[ContractID]
           ,[Version]
           ,[Language]
           ,[Text]
           ,[DownloadUrl])
     VALUES
           (6 
           ,6 
           ,1
           ,'it'
           ,'Ai sensi e per gli effetti di cui agli artt. 1341 e 1342 cod. civ. si approvano espressamente i seguenti articoli: 1) Definizioni; 4) Perfezionamento del Contratto; 5) Attivazione ed erogazione del Servizio; 6) Durata del Contratto e rinnovo; 7) Corrispettivi,  modalità e termini di pagamento, garanzie; 8) Ritardato o mancato pagamento; 9) Obblighi e limitazioni di responsabilità di Aruba; 10) Obblighi e diritti del Cliente; 11) Assistenza e manutenzione; 12) Disciplina e limitazioni delle Opzioni Managed; 13) Sospensione dei Servizi; 14) Recesso; 15) Clausola risolutiva espressa - risoluzione per inadempimento - condizioni risolutive; 16) Modifiche al Contratto e/o alle Policy Aruba; 17) Copyright e licenze; 18) Sicurezza delle informazioni; 19) Disposizioni finali; 21) Ultrattività; 23) Legge applicabile e foro competente'
           ,null)                                 


SET IDENTITY_INSERT [LEGL_ContractContents] OFF 

SET IDENTITY_INSERT [LEGL_OperationContracts] ON

IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_OperationContracts]  WHERE OperationContractID= 3)
	INSERT INTO [ArubaCommSys].[dbo].[LEGL_OperationContracts]
           ([OperationContractID]
           ,[ContractID]
           ,[ServiceName]
           ,[OperationName]
           ,[RelativeIndex]
           ,[IsMandatory]
           ,[IsPreselected]
           ,[IsLinkOnly]
           ,[AvailableOptions])
     VALUES
           (3
           ,3
           ,'Customer'
           ,'Post'
           ,1
           ,0
           ,0
           ,0
           ,2)

IF NOT EXISTS ( SELECT TOP 1 1 FROM dbo.[LEGL_OperationContracts]  WHERE OperationContractID= 4)
	INSERT INTO [ArubaCommSys].[dbo].[LEGL_OperationContracts]
           ([OperationContractID]
           ,[ContractID]
           ,[ServiceName]
           ,[OperationName]
           ,[RelativeIndex]
           ,[IsMandatory]
           ,[IsPreselected]
           ,[IsLinkOnly]
           ,[AvailableOptions])
     VALUES
           (4
           ,4
           ,'Customer'
           ,'Post'
           ,2
           ,0
           ,0
           ,0
           ,1)

update dbo.[LEGL_OperationContracts] set IsMandatory = 1 where OperationContractID = 4

SET IDENTITY_INSERT [LEGL_OperationContracts] OFF

-- SD-GENR SD-VESS
declare @cat int = (select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'DED-SRV');
declare @ctr1 int = (select ContractID from LEGL_Contracts where ContractCode = 'SD-GENR' and CompanyID = 1);
declare @ctr2 int = (select ContractID from LEGL_Contracts where ContractCode = 'SD-VESS' and CompanyID = 1);

if not exists ( select top 1 * from [LEGL_ProductContracts] where [ProductCategoryID] = @cat and ContractID = @ctr1 )
begin
	insert into LEGL_ProductContracts (ContractID, ProductCategoryID, RelativeIndex, IsMandatory, AvailableOptions, IsLinkOnly)
	values (@ctr1, @cat, 0, 1, 1, 0)
end

if not exists ( select top 1 * from [LEGL_ProductContracts] where [ProductCategoryID] = @cat and ContractID = @ctr2 )
begin
	insert into LEGL_ProductContracts (ContractID, ProductCategoryID, RelativeIndex, IsMandatory, AvailableOptions, IsLinkOnly)
	values (@ctr2, @cat, 10, 1, 1, 0)
end

commit
