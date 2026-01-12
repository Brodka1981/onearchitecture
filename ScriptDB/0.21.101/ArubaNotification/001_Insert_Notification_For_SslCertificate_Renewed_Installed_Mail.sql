USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	DECLARE @languageID_EN int
	SET @languageID_EN = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'en')

	DECLARE @languageID_ES int
	SET @languageID_ES = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'es')
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	-----------------------------------------------------
	---------- SSL DV Certificate Installed -------------
	-----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 140

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, N'SSL DV Certificate Renewed')
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'SSL DV Certificate Renewed', @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	-- Parameters
	--NOMEDOMINIO
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'NOMEDOMINIO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'NOMEDOMINIO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	--DATASCADENZACERTIFICATO
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATASCADENZACERTIFICATO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATASCADENZACERTIFICATO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	--DATANUOVASCADENZACERTIFICATO
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATANUOVASCADENZACERTIFICATO')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATANUOVASCADENZACERTIFICATO', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--ANNOCOPYRIGHT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ANNOCOPYRIGHT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ANNOCOPYRIGHT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = '@NOMEDOMINIO@: Conferma rinnovo certificato SSL DV'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
	<!DOCTYPE html>
<html>
    <head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>ARUBA.IT</title>
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family:Segoe, Segoe UI, Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table class="MsoNormalTable" style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba">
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
                                                <td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <!-- Inizio testo -->

                                                    <p>Gentile cliente,<br>
                                                      ti informiamo che il certificato SSL DV con scadenza il <strong>@DATASCADENZACERTIFICATO@</strong> è stato correttamente rinnovato sul tuo sito con dominio <strong>@NOMEDOMINIO@</strong>. Il rinnovo consiste nella emissione automatica e gratuita di un nuovo certificato alla scadenza.</p>

                                                    <p>Il nuovo certificato sarà attivo fino al <strong>@DATANUOVASCADENZACERTIFICATO@</strong></p>

                                                    <p>Ti ricordiamo che, grazie al certificato, il tuo sito è raggiungibile con protocollo di comunicazione sicura su Internet (https).</p>

                                                    <p>Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l''acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.</p>

                                                    <p>In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.</p>

                                                    <p><a href="https://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/ssl-per-servizi-hosting/certificato-ssl.aspx" target="_blank">Consulta la nostra guida</a> per maggiori informazioni.</p>


                                                    
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Cordiali saluti <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Customer Care Aruba S.p.a.</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/home.aspx" target="_blank" style="color: #035791;">www.aruba.it</a>
                                                        <br>
                                                        <a href="http://assistenza.aruba.it/Main/" target="_blank" style="color: #035791;">assistenza.aruba.it</a>
														<br>
                                                        _____________________________________________
                                                        </p>
                                                    </div>
                                                    
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </div>
                         
                                <div align="center">
                                    <table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
                                        <tbody>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    	
</body></html>'
			

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle_IT,@TemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = '@NOMEDOMINIO@: Conferma rinnovo certificato SSL DV'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
	<!DOCTYPE html>
<html>
    <head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>ARUBA.IT</title>
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family:Segoe, Segoe UI, Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table class="MsoNormalTable" style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba">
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
                                                <td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <!-- Inizio testo -->

                                                    <p>Gentile cliente,<br>
                                                      ti informiamo che il certificato SSL DV con scadenza il <strong>@DATASCADENZACERTIFICATO@</strong> è stato correttamente rinnovato sul tuo sito con dominio <strong>@NOMEDOMINIO@</strong>. Il rinnovo consiste nella emissione automatica e gratuita di un nuovo certificato alla scadenza.</p>

                                                    <p>Il nuovo certificato sarà attivo fino al <strong>@DATANUOVASCADENZACERTIFICATO@</strong></p>

                                                    <p>Ti ricordiamo che, grazie al certificato, il tuo sito è raggiungibile con protocollo di comunicazione sicura su Internet (https).</p>

                                                    <p>Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l''acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.</p>

                                                    <p>In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.</p>

                                                    <p><a href="https://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/ssl-per-servizi-hosting/certificato-ssl.aspx" target="_blank">Consulta la nostra guida</a> per maggiori informazioni.</p>


                                                    
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Cordiali saluti <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Customer Care Aruba S.p.a.</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/home.aspx" target="_blank" style="color: #035791;">www.aruba.it</a>
                                                        <br>
                                                        <a href="http://assistenza.aruba.it/Main/" target="_blank" style="color: #035791;">assistenza.aruba.it</a>
														<br>
                                                        _____________________________________________
                                                        </p>
                                                    </div>
                                                    
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </div>
                         
                                <div align="center">
                                    <table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
                                        <tbody>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
    	
</body></html>'
			

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEFAULT,@TemplateContent_DEFAULT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEFAULT,
		       TemplateTitle = @TemplateTitle_DEFAULT,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	----------------------------------------------------
	-------------------- MAIL EN -----------------------
	----------------------------------------------------

	declare @TemplateTitle_EN nvarchar(max)
	set @TemplateTitle_EN = '@NOMEDOMINIO@: DV SSL certificate renewal confirmation'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '<!DOCTYPE html>
<html>
    <head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>ARUBA.IT</title>
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family:Segoe, Segoe UI, Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table class="MsoNormalTable" style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba">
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
                                                <td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <!-- Inizio testo -->

                                                    <p>Dear customer,<br>

 the DV SSL certificate expiring on <strong>@DATASCADENZACERTIFICATO@</strong> has been correctly renewed on your website <strong>@NOMEDOMINIO@</strong>. Renewal consists of the automatic and free issue of a new certificate upon expiration.</p>

                                                    <p>The new certificate will be active until <strong>@DATANUOVASCADENZACERTIFICATO@</strong></p>

                                                    <p>Remember that, thanks to your certificate, your website is reached with the secure communication protocol (https).</p>

                                                    <p>In addition, remember that you will be able to use the same details for the purchase, management or renewal of additional Aruba services.</p>

                                                    <p>At any time, you will be able to disable or revoke the certificate by logging in to the control panel using your login details.</p>

                                                    <p><a href="https://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/ssl-per-servizi-hosting/certificato-ssl.aspx" target="_blank">Check our guide</a> for further information.</p>


                                                    <!-- Fine Testo -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Kind regards <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Aruba S.p.a. Customer Care</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/home.aspx" target="_blank" style="color: #035791;">www.aruba.it</a>
                                                        <br>
                                                        <a href="http://support.aruba.it/Main/" target="_blank" style="color: #035791;">support.aruba.it</a>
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
                                    <table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
                                        <tbody>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A.- VAT Reg. 01573850516 - All rights reserved - </span>
                                                </td>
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


	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_EN AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_EN, @mailDeliveryChannelID,'Html',@TemplateTitle_EN,@TemplateContent_EN )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_EN,
		       TemplateTitle = @TemplateTitle_EN,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	----------------------------------------------------
	-------------------- MAIL ES -----------------------
	----------------------------------------------------

	declare @TemplateTitle_ES nvarchar(max)
	set @TemplateTitle_ES = '@NOMEDOMINIO@: Confirmación de renovación certificado SSL DV'
	
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = '
	<!DOCTYPE html>
<html>
    <head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>ARUBA.IT</title>
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family:Segoe, Segoe UI, Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table class="MsoNormalTable" style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba">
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
                                                <td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <!-- Inizio testo -->

                                                    <p>Estimado cliente,<br>
                                                      te informamos que el certificado SSL DV con vencimiento el <strong>@DATASCADENZACERTIFICATO@</strong> ha sido correctamente renovado en tu sitio con  dominio <strong>@NOMEDOMINIO@</strong>. La renovación consiste en la emisión automática y gratuita de un nuevo certificado a la fecha de vencimiento.</p>

                                                    <p>El nuevo certificado estará activo hasta el <strong>@DATANUOVASCADENZACERTIFICATO@</strong></p>

                                                    <p>Te recordamos que, gracias al certificado, se puede acceder a tu sitio web con protocolo seguro de transferencia de hipertexto (https).</p>

                                                    <p>Además te recordamos que podrás utilizar los mismos datos para la compra, la gestión o la renovación de otros servicios Aruba.</p>

                                                    <p>En cualquier momento puedes desactivar o revocar el certificado accediendo al panel de control con tus credenciales.</p>

                                                    <p><a href="https://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl/ssl-per-servizi-hosting/certificato-ssl.aspx" target="_blank">Consulta nuestra guía</a> por más información.</p>


                                                    <!-- Fine Testo -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Saludos Cordiales <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Servicio Clientes Aruba S.p.A.</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/home.aspx" target="_blank" style="color: #035791;">https://www.aruba.it/es/home.aspx</a>
                                                        <br>
                                                        <a href="http://assistenza.aruba.it/Main/" target="_blank" style="color: #035791;">asistencia.aruba.it</a>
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
                                    <table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
                                        <tbody>
                                            <tr>
                                                <td style="padding:0; height:22.5px">
                                                    <p>&nbsp;</p>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A.- P.I. 01573850516 - Todos los derechos reservados - </span>
                                                </td>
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

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_ES AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_ES, @mailDeliveryChannelID,'Html',@TemplateTitle_ES,@TemplateContent_ES )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_ES,
		       TemplateTitle = @TemplateTitle_ES,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	

GO	
COMMIT
GO
