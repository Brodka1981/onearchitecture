USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
     
    DECLARE @notificationTypeId int
	DECLARE @notificationId int
	DECLARE @notificationtTemplateId int
    DECLARE @LanguageCode VARCHAR(2) 
    DECLARE @NotificationName NVARCHAR(250)
	DECLARE @DeliveryChannelName NVARCHAR(250)
    DECLARE @companyId int
	DECLARE @brandId int
    DECLARE @deliveryChannelId int
    declare @TemplateContent nvarchar(max)
	DECLARE @languageID int	
    DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_section int
    DECLARE @modifiedBy nvarchar(50)
    DECLARE @ParameterName NVARCHAR(50)
    DECLARE @ParameterTypeId int
    DECLARE @ParameterIsMandatory bit
 

     
    --Parameters
	SET @brandId = 2
	SET @companyId = 1
	SET @DeliveryChannelName = 'Mail'
    SET @modifiedBy = N'system'
    SET @NotificationName = 'Dedicated Server Order Saved'
    SET @LanguageCode = 'it'
    SET @TemplateContent = '<html><head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">        
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba.it">
                                                    </a>
                                                </td>
                                                <td style="padding:15px 0;"></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <!-- # Header -->
                                <!-- Content page -->
                                <div align="center">
                                    <table style="background-color:#fff; width: 600px; margin: 0 auto;	text-align: left; border:0; padding: 20px; border: 1px solid #dfdfdf;">
                                        <tbody>
                                            <tr>
                                                <td style="font-family:''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                                                    <!-- Inizio testo -->

                                                    <p>Gentile Cliente,<br/>
														la presente a conferma dell''ordine @ORDERID@ relativo al servizio Server Dedicati/Housing, effettuato in data @DATE@.<br/><br/>

														<strong>RIEPILOGO ORDINE:</strong><br/><br/>

														@ORDERDETAILS@<br/><br/>

														Costo Mensile: @PARTIALTOT@ euro + IVA<br/>
														Costo per @MONTHS@ Mesi: @TOTMONTHS@ euro + IVA<br/>
														Costo Attivazione: @ACTIVATION@ euro + IVA<br/><br/>

														Totale:		       @TOTAL@ euro + iva<br/>
														{VOUCHERDISCOUNT_SECTION=TRUE}Sconto Voucher:    @VOUCHERDISCOUNT@ euro iva esclusa {/VOUCHERDISCOUNT_SECTION}<br/><br/>

														---------------------------------------------------<br/>
														@TOTALWITHOUTVAT@ euro iva esclusa<br/>
														(@TOTALWITHVAT@ euro iva compresa)<br/><br/>

														La durata del servizio decorrerà dell''invio dell’e-mail di conferma attivazione da parte di Aruba.<br/>
														------------------------------------------------------------------------<br/><br/>

														<strong>ATTIVAZIONE</strong> <br/>

														A seguito della registrazione del pagamento da parte di Aruba, verrà inviata un''e-mail contenente un link per l''accettazione on-line delle clausole contrattuali.<br/>
														Per ricevere l''e-mail di conferma attivazione, contenente le credenziali di accesso al Server, sarà necessario cliccare sul link ed accettare il contratto on-line.<br/>
														Non sarà richiesto l''invio di nessuna documentazione cartacea.<br/><br/>

														------------------------------------------------------------------------<br/><br/>

														<strong>PAGAMENTO</strong><br/><br/>

														Il pagamento potrà essere effettuato con una delle seguenti modalità.<br/><br/>

														PayPal<br/>
														E'' possibile procedere al pagamento tramite circuito Paypal cliccando al seguente <a href=''http://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@ORDERID@''>link</a><br/>
														Se non si possiede un conto PayPal, è possibile attivarlo alla pagina <a href=''http://www.paypal.it/it''>http://www.paypal.it/it</a><br/><br/>

														Carta di Credito<br/>
														Qualora desideri effettuare il pagamento con Carta di Credito è possibile procedere cliccando sul seguente <a href=''http://pay.aruba.it/gespay-serverdedicati.aruba.it/pay.asp?IDOrdine=@ORDERID@''>link</a><br/><br/>

														Bonifico Bancario<br/>
														Coordinate per il pagamento:<br/>
														UBI BANCA S.p.A.<br/>
														Agenzia: Soci<br/>
														Conto corrente intestato a Aruba S.p.A.<br/>
														IBAN: IT60U0311171336000000003030<br/>
														SWIFT/BIC: BLOPIT22<br/><br/>

														Bollettino Postale<br/>
														E'' possibile scaricare il Bollettino Postale eseguendo l''accesso con login e password al seguente <a href=''http://pagamenti.aruba.it''>link</a> <br/><br/>

														Tutti i dettagli sulle modalità di pagamento e le tempistiche di accredito sono disponibili sulle nostre guide: <a href=''https://guide.serverdedicati.aruba.it/modalita-pagamento-tempistiche-accredito-registrazione.aspx''>https://guide.serverdedicati.aruba.it/modalita-pagamento-tempistiche-accredito-registrazione.aspx</a><br/><br/>

														------------------------------------------------------------------------<br/><br/>

														DATI INTESTATARIO SERVIZIO<br/>
														{ISCOMPANY_SECTION=TRUE}
														Ragione sociale: @LASTNAME@<br/>
														{/ISCOMPANY_SECTION}
														{ISCOMPANY_SECTION=FALSE}
														Nome: @FIRSTNAME@<br/>
														Cognome o ragione sociale: @LASTNAME@<br/>
														{/ISCOMPANY_SECTION}
														Codice fiscale: @FISCALCODE@<br/>
														Partita iva: @VATNUMBER@<br/>
														Indirizzo: @ADDRESS@<br/>
														Comune: @CITY@<br/>
														Provincia: @PROVINCE@<br/>
														Cap: @ZIPCODE@<br/>
														Tel: @PHONE@<br/>
														Fax: @FAX@<br/>
														Email: @EMAIL@<br/><br/>
									
														</p>
														
                                                    <!-- Fine Testo -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Aruba S.p.A. <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Servizio Server Dedicati ed Housing</strong>
                                                        <br>
                                                        <a href="http://www.aruba.it" target="_blank" style="color: #035791;">http://www.aruba.it</a>
                                                        <br>
                                                        <a href="https://serverdedicati.aruba.it" target="_blank" style="color: #035791;">http://serverdedicati.aruba.it/</a>
                                                        <br>
                                                        <a href="https://assistenza.aruba.it" target="_blank" style="color: #035791;">http://assistenza.aruba.it/</a>
														<br>
														<a href="https://assistenza.aruba.it" target="_blank" style="color: #035791;">http://guide.serverdedicati.aruba.it/</a>
														<br>
                                                        _____________________________________________
                                                        </p>
                                                    </div>
                                                    <!-- # signature -->
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </div>
                                <!-- # Content -->
                                <!-- Footer -->
                                <div align="center">
                                <table border="0" cellpadding="0" cellspacing="0" style="width:450.0pt" width="600">
                                  <tbody>
                                    <tr>
                                      <td style="padding:0; height:22.5px">
                                      <p>&nbsp;</p>
                                      </td>
                                    <td style="padding:15px 0; text-align:center; font-size:12px; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;"><span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A. - P.I. 01573850516 - All rights reserved - </span></td>
                                    </tr>
                                    <tr>
                                      <td style="padding:0; height:22.5px">
                                      <p>&nbsp;</p>
                                      </td>
                                    </tr>
                                  </tbody>
                                </table>
                                </div>
                                <!-- # Footer -->
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    	<!-- # Newsletter -->

</body></html>'
    
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')    
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')    
    SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)             
    SET @notificationTypeId = (SELECT NotificationTypeID FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = @NotificationName)	
	SET @deliveryChannelId = (SELECT ID FROM [dbo].[DeliveryChannels] WHERE Name = @DeliveryChannelName)
	SET @notificationTypeId = (SELECT NotificationTypeID FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = @NotificationName)
	set @notificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
    
	 
	 UPDATE [dbo].[NotificationTemplate]
	 SET [TemplateContent] = @TemplateContent, MailFormat = 'Html', ModifiedBy = @modifiedBy, ModifiedOnUtc = GETDATE()
	WHERE [NotificationID] = @notificationId AND LanguageID = @languageID and ChannelID = @deliveryChannelId

	--ANNOCOPYRIGHT
    SET @ParameterName = 'ANNOCOPYRIGHT'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @notificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@notificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	--ISCOMPANYSECTION
    SET @ParameterName = 'ISCOMPANY_SECTION'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @notificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@notificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	
GO  
COMMIT
GO