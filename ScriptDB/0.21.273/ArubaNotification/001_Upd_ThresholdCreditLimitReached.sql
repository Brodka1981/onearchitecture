USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @insertedParameterTypeID_string int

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
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	----------------------------------------------------------
	----------Customer created-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 87

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Credit Limit Alert'

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2


	-- Notification
	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	--Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ISSUE_DATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, 'ISSUE_DATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = 'ISSUE_TIME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, 'ISSUE_TIME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = N'<html>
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
                                                                                                        ti informiamo che il tuo account @USERNAME@ ha raggiunto la soglia minima di credito disponibile di € @CREDIT_THRESHOLD@ il @ISSUE_DATE@ alle @ISSUE_TIME@.
                                                                                                         </p> 
                                                                                                         <br />
                                                                                                    <p>Ricarica subito il tuo credito per non disattivare i tuoi servizi! Puoi farlo direttamente online scegliendo la modalità di pagamento che preferisci. </p>
                                                                                                         <br />
																											<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RICARICA SUBITO</a></p>
                                                                                                         <br />
                                                                                                    <!-- -->
                                                                                                    <p>Ti ricordiamo che in caso di esaurimento del credito i tuoi servizi Cloud verranno disattivati fino a quando non effettuerai una nuova ricarica.</p>
                                                                                                    <div style="color:#000; font-size: 14px;">
                                                                                                    <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Non hai ancora attivato il servizio di autoricarica?</h3>
                                                                                                    <p><strong>Con il servizio di autoricarica hai la possibilità di ricaricare automaticamente il tuo credito</strong> 
                                                                                                        attraverso la modalità di pagamento che preferisci. Impostarla è semplice: stabilisci la soglia minima di credito raggiunta la quale avverrà l’autoricarica, scegli il metodo di pagamento e l’importo della ricarica. In questo modo 
                                                                                                        <strong>non dovrai più preoccuparti di restare senza credito</strong>, 
                                                                                                        , ma riceverai comunque una conferma dell’avvenuta ricarica. Puoi attivare e disattivare l’autoricarica in qualsiasi momento dalla tua area clienti.
                                                                                                    </p>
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
                                                            <span>Copyright ©2016 Aruba S.p.A.- P.I. 01573850516 - All rights reserved -</span>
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
		   SET TemplateContent = @TemplateContent_IT
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT
		   AND [ChannelID] =  @mailDeliveryChannelID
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
																						 te informamos que tu cuenta @USERNAME@ ha alcanzado el umbral mínimo de crédito disponible de € @CREDIT_THRESHOLD@ el @ISSUE_DATE@ a las @ISSUE_TIME@. </p> 
																							<p>¡Recarga ahora tu crédito para no desactivar tus servicios! Puedes hacerlo directamente online eligiendo la modalidad de pago que prefieras. </p>
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECARGAR AHORA</a></p>
																							<!-- -->
																							<p>Te recordamos que en caso de que se agote el crédito, tus servicios Cloud serán desactivados hasta que realices una nueva recarga.</p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">¿No has aún activado el servicio de recarga automática?</h3>
																									<p><strong>Con el servicio de recarga automática tienes la posibilidad de recargar automáticamente tu crédito</strong> a través de la modalidad de pago que prefieras. La configuración es simple: establece el valor umbral mínimo de crédito a partir del cual se realizará la recarga automática, selecciona el método de pago y el importe de la recarga. De esta manera <strong>no deberás preocuparte de quedarte sin crédito</strong>, pero recibirás de todos modos confirmación de la recarga efectuada. Puedes activar y desactivar la recarga automática en cualquier momento desde tu área clientes.</p>
</p>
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
		   SET TemplateContent = @TemplateContent_ES
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES
		   AND [ChannelID] =  @mailDeliveryChannelID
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
																						 your account @USERNAME@ reached the credit threshold of € @CREDIT_THRESHOLD@ on the @ISSUE_DATE@ at @ISSUE_TIME@. </p> 
																							<p>Top-up your credit now to make sure your services stay active! You can top-up online using the payment option you prefer. </p>
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">TOP-UP NOW</a></p>
																							<!-- -->
																							<p>We remind you that if your credit runs out your Cloud services will be disabled until your next top-up.</p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Haven''t activated the auto top-up service yet?</h3>
																									<p><strong>With the automatic top-up service, you can top up your credit automatically</strong> using your preferred payment method. It''s easy to set up: set your minimum threshold for auto top-up, then choose your payment method and top-up amount. This means <strong>you won''t have to worry about running out of credit again</strong>, but you''ll still get confirmation of the top-up. You can activate and cancel the auto top-up at any time in your customer area.</p>
</p>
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
		   SET TemplateContent = @TemplateContent_EN
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN
		   AND [ChannelID] =  @mailDeliveryChannelID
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

																							<p>Cher(chère) client(e),<br>
																						 veuillez noter que votre compte @USERNAME@ a atteint le seuil minimum de crédit disponible de @CREDIT_THRESHOLD@ € le @ISSUE_DATE@ à @ISSUE_TIME@ heures. </p> 
																							<p>Veuillez recharger votre crédit pour vous assurer que vos services restent actifs! Vous pouvez recharger votre compte en utilisant le moyen de paiement de votre choix. </p>
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECHARGER MAINTENANT</a></p>
																							<!-- -->
																							<p>Nous vous rappelons que si votre crédit est épuisé, vos services Cloud seront désactivés jusqu''à la prochaine recharge.</p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Le service de recharge automatique n''est pas encore actif ?</h3>
																									<p><strong>avec la recharge automatique, vous pouvez recharger votre crédit automatiquement</strong> en choisissant un moyen de paiement. Sa mise en place est simple : définissez le seuil minimum de crédit à atteindre pour activer la recharge automatique, choisissez le moyen de paiement et le montant de la recharge. Ainsi, <strong>ne vous souciez plus du crédit restant</strong>, mais vous recevrez toujours une confirmation de la recharge effectuée. Vous pouvez activer et désactiver la recharge automatique à tout moment depuis votre Espace client.</p>
</p>
																							</div>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Vous pouvez mettre en place et changer la limite du crédit à tout moment depuis votre Espace client. Une fois le seuil atteint, vous recevrez un e-mail et un SMS pour vous prévenir que votre crédit est presque épuisé. Rendez-vous dans votre espace client pour définir votre limite de crédit. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus de détails.</p>
																							</div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service client Cloud à votre service</h3>
																									<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pourrez à tout moment ouvrir un ticket et envoyer vos questions techniques directement à notre équipe spécialisée.</p>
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
		   SET TemplateContent = @TemplateContent_FR
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_FR
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = @TemplateContent_EN

	IF EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEFAULT
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @mailDeliveryChannelID
	END


GO	
COMMIT
GO