USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @insertedParameterTypeID_string int
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')

	DECLARE @languageID_EN int
	SET @languageID_EN = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'en')

	DECLARE @languageID_ES int
	SET @languageID_ES = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'es')

	DECLARE @languageID_FR int
	SET @languageID_FR = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'fr')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1

	
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	----------------------------------------------------------
	----------Customer created-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int = 135
	DECLARE @notificationTypeDescription NVARCHAR(255) = N'Cloud Credit Limit Alert Autorecharge Active'

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @notificationTypeDescription)
	END


	-- Notification
	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END	
	ELSE 
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationTypeDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	
	DECLARE @USERNAME_parameter varchar(200) = N'USERNAME'
	DECLARE @COMPANY_SIGNATURE_parameter varchar(200) = N'COMPANY_SIGNATURE'
	DECLARE @COMPANY_MAIN_WEBSITE_parameter varchar(200) = N'COMPANY_MAIN_WEBSITE'
	DECLARE @COMPANY_CART_LINK_parameter varchar(200) = N'COMPANY_CART_LINK'
	DECLARE @CREDIT_THRESHOLD_parameter varchar(200) = N'CREDIT_THRESHOLD'
	DECLARE @USER_LANG_parameter varchar(200) = N'USER_LANG'
	
	
    DECLARE @TemplateTitle_IT nvarchar(max) = 'Avviso prossima ricarica automatica per il tuo credito Aruba Cloud'
	DECLARE @TemplateTitle_FR nvarchar(max) = 'Avis de prochaine recharge automatique pour votre crédit Aruba Cloud'
	DECLARE @TemplateTitle_ES nvarchar(max) = 'Aviso de próxima recarga automática para tu crédito Aruba Cloud'
	DECLARE @TemplateTitle_EN nvarchar(max) = 'Reminder of the upcoming auto top-up for your Aruba Cloud credit'
	DECLARE @TemplateTitle_DEF nvarchar(max) = 'Reminder of the upcoming auto top-up for your Aruba Cloud credit';
	
	--Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @USERNAME_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @USERNAME_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_SIGNATURE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_SIGNATURE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--COMPANY_MAIN_WEBSITE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_MAIN_WEBSITE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_MAIN_WEBSITE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_CART_LINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_CART_LINK_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_CART_LINK_parameter, @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--CREDIT_THRESHOLD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @CREDIT_THRESHOLD_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @CREDIT_THRESHOLD_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--USER_LANG
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @USER_LANG_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @USER_LANG_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = N'<!DOCTYPE html>
<html>
<head>
            <meta http-equiv="content-type" content="text/html; charset=UTF-8">
            <meta charset="utf-8">
            <title>CLOUD ARUBA</title>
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
                                                                                                    <a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">
                                                                <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Cloud Aruba">
                                                            </a>
                                                                                            </td>
                                                                                            <td style="padding:15px 0"></td>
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
                                                                                            <td>
                                                                                                    <!-- -->

                                                                                                    <p>Gentile Cliente,<br>
																						 ti informiamo che il tuo account @USERNAME@ ha raggiunto la soglia minima di credito disponibile di € @CREDIT_THRESHOLD@. </p> 
                                                                                                    <div style="color:#000; font-size: 14px;">
                                                                                                        <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La procedura di autoricarica è già stata attivata</h3>
                                                                                                                <p>Riceverai una mail di conferma non appena la tua ricarica sarà stata effettuata.</p>
                                                                                                                <p>Ti ricordiamo che all''interno della tua Area Clienti potrai gestire tutte le impostazioni della ricarica automatica.</p>
                                                                                                        </div>
                                                                                                        <hr>




                                                                                                        <div style="color:#000; font-size: 14px;">
                                                                                                        <p>Nel caso cui l’operazione di autoricarica non dovesse andare a buon fine (perché, ad esempio, la tua carta di credito è scaduta o il tuo credito PayPal è insufficiente), riceverai un’apposita comunicazione. Il tal caso, dovrai provvedere a ricaricare il tuo credito manualmente per evitare che, ad esaurimento del credito, i tuoi servizi Cloud vengano disattivati fino a quando non effettuerai una nuova ricarica.</p>



                                                                                                   </div>
                                                                                                    <hr>
                                                                                                    <div style="color:#000; font-size: 14px;">
                                                                                                            <p>In ogni momento, attraverso la tua Area Clienti personale, puoi impostare e modificare il valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare. Imposta subito il valore soglia nella tua Area Clienti.  <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.</p>
                                                                                                    </div>
                                                                                                    <!-- -->
                                                                                                    <hr>
                                            
                                                                                                    <div style="color:#000; font-size: 14px;">
                                                                                                    <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il Customer Care Cloud al tuo servizio</h3>
                                                                                                            <p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.</p>
</p>
                                                                                                    </div>
                                                                                                    <!-- signature -->
                                                                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                                                                            @COMPANY_SIGNATURE@
                                                                                                    </div>
                                                                                                    <!-- # signature -->
                                                                                            </td>
                                                                                    </tr>
                                                                                    <tr>
                                        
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
                                                            <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©2017 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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

	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_IT,
		       TemplateTitle = @TemplateTitle_IT
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT
		   AND [ChannelID] =  @mailDeliveryChannelID
	END	
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle_IT,@TemplateContent_IT )
	END	

	
	----------------------------------------------------
	-------------------- MAIL ES -----------------------
	----------------------------------------------------

	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = N'<!DOCTYPE html>
<html>
<head>
	<meta http-equiv="content-type" content="text/html; charset=UTF-8">
	<meta charset="utf-8">
	<title>CLOUD ARUBA</title>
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
																							<a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Cloud Aruba">
                                                    </a>
																					</td>
																					<td style="padding:15px 0"></td>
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
																					<td>
																							<!-- -->

																							<p>Estimado Cliente,<br>
																						    te informamos que tu cuenta @USERNAME@ ha alcanzado el umbral mínimo de crédito disponible de € @CREDIT_THRESHOLD@. </p> 
																							<div style="color:#000; font-size: 14px;">
																								<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">El procedimiento de recarga automática resulta ya activado</h3>
																										<p>Recibirás un correo electrónico de confirmación una vez que tu recarga haya sido efectuada.</p>
																										<p>Te recordamos que dentro de tu Área Clientes podrás gestionar la configuración de la recarga automática.</p>
																								</div>
																								<hr>
																								<div style="color:#000; font-size: 14px;">
																								<p>En el caso que el pago automático a través del servicio de recarga automática no tuviera éxito (porque, a modo de ejemplo, tu tarjeta de crédito hubiera vencido o tu crédito PayPal fuese insuficiente), recibirás una notificación. En dicho caso, deberás proceder a recargar tu crédito manualmente para evitar que, cuando éste se agote, tus servicios Cloud sean desactivados hasta que realices una nueva recarga.</p>
																						   </div>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>En cualquier momento, a través de tu Área Clientes personal, puedes configurar y modificar el valor de umbral para tu crédito, el cual una vez superado se te enviará automáticamente un correo electrónico y un SMS para recordarte que tu crédito está a punto de agotarse. Configura ahora el valor de umbral en tu Área Clientes. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Haz clic aquí</a> para más detalles.</p>
																							</div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">El Customer Care Cloud a tu servicio</h3>
																									<p>Iniciando sesión con el login y la contraseña de Aruba, en cualquier momento podrás abrir un ticket y enviar tus solicitudes técnicas directamente al departamento de competencia.</p>
</p>
																							</div>
																							<!-- signature -->
																							<div style="color: #666;font-size:13px;font-style:italic;">
																									@COMPANY_SIGNATURE@
																							</div>
																							<!-- # signature -->
																					</td>
																			</tr>
																			<tr>
								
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
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©2017 Aruba S.p.A.- P.I. 01573850516 - Todos los derechos reservados - </span>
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

	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_ES AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_ES,
		       TemplateTitle = @TemplateTitle_ES
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	ELSE
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_ES, @mailDeliveryChannelID,'Html',@TemplateTitle_ES,@TemplateContent_ES )
	END		
	
	----------------------------------------------------
	-------------------- MAIL EN -----------------------
	----------------------------------------------------

	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = N'<!DOCTYPE html>
<html>
<head>
	<meta http-equiv="content-type" content="text/html; charset=UTF-8">
	<meta charset="utf-8">
	<title>ARUBA CLOUD</title>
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
																							<a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Aruba Cloud">
                                                    </a>
																					</td>
																					<td style="padding:15px 0"></td>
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
																					<td>
																							<!-- -->

																							<p>Dear Customer,<br>
                                                                                                your account @USERNAME@ has reached the credit threshold of € @CREDIT_THRESHOLD@. </p> 
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">The auto top-up has already been activated</h3>
                                                                                                            <p>You will receive a confirmation email as soon as your top-up has been successful.</p>
																									<p>Please note that you can manage all the settings of the auto top-ups in your Customer Area.</p>
                                                                                                    </div>
                                                                                                    <hr>
                                                                                                    <div style="color:#000; font-size: 14px;">
																									<p>You will receive a message if the auto top-up has not been successful (if your credit card has expired or you do not have enough PayPal credit, for example). If this happens, you will need to top up your credit manually; otherwise, when your credit runs out, your Cloud services will be disabled until you next top up.</p>
                                                                                                    </div>
                                                                                                    <hr>
                                                                                                    <div style="color:#000; font-size: 14px;">
                                                                                                            <p>You can set a different threshold at any time from your Customer Area so that if this limit is exceeded, you will automatically receive an email and a text message to remind you that your credit is about to run out. Set your threshold now in your Customer Area. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Click here</a> for further details.</p>
                                                                                                    </div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Cloud Customer Care at your service</h3>
																									<p>By signing in with your Aruba username and password, you can send your technical questions at any time straight to our support team.</p>
</p>
																							</div>
																							<!-- signature -->
																							<div style="color: #666;font-size:13px;font-style:italic;">
																									@COMPANY_SIGNATURE@
																							</div>
																							<!-- # signature -->
																					</td>
																			</tr>
																			<tr>
								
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
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©2017 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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

	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_EN AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_EN,
		       TemplateTitle = @TemplateTitle_EN
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	ELSE
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_EN, @mailDeliveryChannelID,'Html',@TemplateTitle_EN,@TemplateContent_EN )
	END
	----------------------------------------------------
	-------------------- MAIL FR -----------------------
	----------------------------------------------------

	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = N'<!DOCTYPE html>
<html>
<head>
	<meta http-equiv="content-type" content="text/html; charset=UTF-8">
	<meta charset="utf-8">
	<title>ARUBA CLOUD</title>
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
																							<a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Aruba Cloud">
                                                    </a>
																					</td>
																					<td style="padding:15px 0"></td>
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
																					<td>
																							<!-- -->

																							<p>Cher(ère) client(e),<br>
																						 nous vous informons que votre compte @USERNAME@ a atteint le seuil de crédit minimum disponible de @CREDIT_THRESHOLD@ €. </p> 
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La procédure de recharge automatique est déjà activée</h3>
																									<p>Vous recevrez un e-mail de confirmation dès que votre recharge aura été effectuée.</p>
																									<p>Nous vous rappelons que depuis votre Espace client, vous pouvez gérer toutes les options de la recharge automatique.</p>
																							</div>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Si l''opération de recharge automatique ne peut être effectuée (par exemple parce que votre carte bancaire a expiré ou que votre disponibilité sur PayPal est insuffisante), nous vous avertirons par e-mail. Dans ce cas, vous devrez recharger votre crédit manuellement afin d’éviter qu''à l''épuisement du crédit, vos services Cloud soient désactivés jusqu''à ce que vous fassiez une nouvelle recharge.</p>
																							</div>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Vous pouvez changer la limite du crédit à tout moment depuis votre Espace client. Une fois ce seuil dépassé, vous recevrez automatiquement un e-mail ou un SMS pour vous prévenir que votre crédit arrive à épuisement. Définissez la limite depuis votre Espace client. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus de détails.</p>
																							</div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service client Cloud à votre service</h3>
																									<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pouvez à tout moment ouvrir un ticket et envoyer vos questions techniques directement à notre équipe spécialisée.</p>
</p>
																							</div>
																							<!-- signature -->
																							<div style="color: #666;font-size:13px;font-style:italic;">
																									@COMPANY_SIGNATURE@
																							</div>
																							<!-- # signature -->
																					</td>
																			</tr>
																			<tr>
								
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
                                                    <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;"><br>
                                                    <span>Copyright ©2017 Aruba S.p.A.- P.I. 01573850516 - Tous droits réservés - </span>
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

	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_FR AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_FR,
		       TemplateTitle = @TemplateTitle_FR
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_FR
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	ELSE	
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_FR, @mailDeliveryChannelID,'Html',@TemplateTitle_FR,@TemplateContent_FR )
	END	

	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = @TemplateContent_EN


	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEFAULT,
		   TemplateTitle = @TemplateTitle_EN
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	ELSE
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEF,@TemplateContent_DEFAULT )
	END	


GO	
COMMIT TRANSACTION