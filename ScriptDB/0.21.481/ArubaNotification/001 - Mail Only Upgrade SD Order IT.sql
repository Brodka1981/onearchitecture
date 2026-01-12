USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @notificationTypeId int
	DECLARE @mailDeliveryChannelID int
	declare @TemplateTitle nvarchar(max)		
	declare @TemplateContent nvarchar(max)
	DECLARE @insertedNotificationId int
	DECLARE @notificationTypeName nvarchar(max)
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @companyId int
	DECLARE @brandId int
	declare @LanguageCode nvarchar(max)		
	declare @ServiceTypeCode nvarchar(max)		
	declare @MailFormat nvarchar(max)	
	DECLARE @languageID int
	DECLARE @serviceTypeID int
	DECLARE @modifiedBy nvarchar(50)
	
	-----------------------SETTINGS------------------------------------------------------------------
	SET @companyId = 1
	SET @brandId = 2	
	SET @modifiedBy = N'system'
	SET @notificationTypeId = 160	
	SET @notificationTypeName = 'Dedicated Server Only Upgrade Order'
	SET @mailDeliveryChannelID = 1
	SET @LanguageCode = 'it'
	SET @MailFormat = 'Html'
	set @TemplateTitle = 'Conferma ordine upgrade Server Dedicato nr. @ORDERID@'
	set @TemplateContent = '<html><head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
		<style>
		.btn{
			background: #f86313;
			background: -moz-linear-gradient(top,rgba(248,122,19,1) 0%,rgba(248,99,19,1) 100%);
			background: -webkit-gradient(left top,left bottom,color-stop(0%,rgba(248,122,19,1)),color-stop(100%,rgba(248,99,19,1)));
			background: -webkit-linear-gradient(top,rgba(248,122,19,1) 0%,rgba(248,99,19,1) 100%);
			background: -o-linear-gradient(top,rgba(248,122,19,1) 0%,rgba(248,99,19,1) 100%);
			background: -ms-linear-gradient(top,rgba(248,122,19,1) 0%,rgba(248,99,19,1) 100%);
			background: linear-gradient(to bottom,rgba(248,122,19,1) 0%,rgba(248,99,19,1) 100%);
			border-radius: 3px;
			moz-border-radius: 3px;
			-webkit-border-radius: 3px;
			background-clip: padding-box;
			-webkit-box-shadow: 0 2px 0 0 #ba500f;
			-moz-box-shadow: 0 2px 0 0 #ba500f;
			box-shadow: 0 2px 0 0 #ba500f;
			text-shadow: 0 -1px 1px rgba(0,0,0,.3);
			color: #fff;
			text-align: left;
			text-decoration: none;
			display: inline-block;
			padding: 7px 15px;
			cursor: pointer;
			line-height: 1;
			border: 0;
			text-align: center;
			font-size: 1.15em;
				border: 0;
			font-weight: 400;
			}
		</style>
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
														grazie per aver fatto un ordine di upgrade su Aruba.<br/><br/>

														Di seguito riportiamo le informazioni necessarie ai fini dell''attivazione dei servizi richiesti. <br/>
														Se non lo hai ancora fatto, concludi e conferma subito il tuo ordine effettuando il pagamento.
														<br/><br/>
														<div style="text-align:center;">	
														<a class="btn" href="https://pagamenti.aruba.it/RiepilogoOrdine.aspx?IdOrdine=@ORDERID@&amp;Lang=IT&amp;TipoPagamento=PP" target="_blank" title="PAGA ORA CON PAYPAL">PAGA ORA CON PAYPAL</a><br/><br/>
														<a class="btn" href="https://pagamenti.aruba.it/RiepilogoOrdine.aspx?IdOrdine=@ORDERID@&amp;Lang=IT&amp;TipoPagamento=CC" target="_blank" title="PAGA ORA CON CARTA DI CREDITO">PAGA ORA CON CARTA DI CREDITO</a>
														</div>
														<br/><br/>

														@ORDERDETAILS@<br/><br/>
 														
														L’ordine è stato eseguito con la login: @LOGIN@ <br/>
														Nome server: @SERVERNAME@ <br/>

														Costo Upgrade Accessori: @ACTIVATIONUPGACC@ euro (iva esclusa)<br/>
														Conguaglio mensilità rimanenti fino al @EXPIRATIONDATE@: @ADJUSTUPGDURATION@ mesi<br/>
														{TOTALDISCOUNT_SECTION=TRUE}
														@TOTALDISCOUNT@<br/>
														{/TOTALDISCOUNT_SECTION}														
														---------------------------------------------------<br/>
														Totale: @TOTALWITHVAT@ euro (iva inclusa)<br/><br/>
														<br/>
														<strong>ULTERIORI INFORMAZIONI SUL PAGAMENTO</strong><hr/><br/>
														
														<b style="color: #666;">BONIFICO BANCARIO</b><br/><br/>
														<b>UBI BANCA S.p.A.</b><br/>
														<i>Agenzia:</i> <b>Soci</b><br/>
														<i>Conto Corrente intestato a</i> <b>Aruba S.p.A.</b><br/>
														<b>IBAN: IT60U0311171336000000003030</b><br/>
														<b>SWIFT/BIC: BLOPIT22</b><br/>
														<br/>
														<b>CAUSALE: @ORDERID@</b><br/>
														<br/>
														<b>La causale è molto importante.</b><br/>
														<b>Inserendo questo dato come indicato potremo attivare il servizio più velocemente.</b><br/>
														<br/><br/>	
														<a href="https://guide.serverdedicati.aruba.it/pagamento-fatturazione/gestione-pagamenti.aspx">Maggiori informazioni sulle modalità di pagamento</a><br/><br/>
														Trascorsi 90 giorni dalla data dell''ordine senza che sia pervenuto il relativo pagamento, la richiesta sarà annullata.
														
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

	-----------------------END SETTINGS---------------------------------------------------------------
	
	-----------------------READ DATA------------------------------------------------------------------
	SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')
	SET @serviceTypeID = (select ServiceTypeID from ServiceTypes WHERE UPPER(ServiceTypeName) = @ServiceTypeCode)
	SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null)
	-----------------------END READ DATA------------------------------------------------------------------


	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @notificationTypeName)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationTypeName, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END



	-----------------------	PARAMETERS ---------------------------------------------------------------		

	--ACTIVATION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ACTIVATION', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ACTIVATIONUPGACC
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ACTIVATIONUPGACC')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ACTIVATIONUPGACC', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ADDRESS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ADDRESS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ADDRESS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ANNOCOPYRIGHT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ANNOCOPYRIGHT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ANNOCOPYRIGHT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--CITY
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CITY')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CITY', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--DATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--EMAIL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EMAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EMAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--FAX
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FAX')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FAX', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--FIRSTNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FIRSTNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FIRSTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--FISCALCODE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'FISCALCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'FISCALCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--LASTNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LASTNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LASTNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--MAILSUBJECT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MAILSUBJECT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MAILSUBJECT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--MONTHS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MONTHS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ORDERDETAILS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDETAILS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PARTIALTOT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PARTIALTOT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PARTIALTOT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PHONE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PHONE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PHONE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PROVINCE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PROVINCE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PROVINCE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--SERVERTYPE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SERVERTYPE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SERVERTYPE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTAL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTAL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTAL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTALDISCOUNT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALDISCOUNT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALDISCOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTALWITHOUTVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHOUTVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHOUTVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTALWITHVAT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALWITHVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALWITHVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTMONTHS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTMONTHS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTMONTHS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--VATNUMBER
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VATNUMBER')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VATNUMBER', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--VOUCHERDISCOUNT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERDISCOUNT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERDISCOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ZIPCODE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ZIPCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ZIPCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ISCOMPANY_SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ISCOMPANY_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ISCOMPANY_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--TOTALDISCOUNT_SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TOTALDISCOUNT_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TOTALDISCOUNT_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--VOUCHERDISCOUNT_SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERDISCOUNT_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERDISCOUNT_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--LOGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--SERVERNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'SERVERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'SERVERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--EXPIRATIONDATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EXPIRATIONDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EXPIRATIONDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--ADJUSTUPGDURATION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ADJUSTUPGDURATION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ADJUSTUPGDURATION', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
				
	-----------------------	PARAMETERS ---------------------------------------------------------------
	



	----------------------- NOT TOUCH THIS -----------------------------------------------------------
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
	END	
	ELSE
	BEGIN

		UPDATE NotificationTemplate
			SET TemplateContent = @TemplateContent,
				TemplateTitle = @TemplateTitle,
				MailFormat = @MailFormat
			WHERE [NotificationID] = @insertedNotificationId 
			AND [LanguageID] = @languageID 
			AND [ChannelID] =  @mailDeliveryChannelID
	END
	----------------------- NOT TOUCH THIS -----------------------------------------------------------
GO	
COMMIT
GO
