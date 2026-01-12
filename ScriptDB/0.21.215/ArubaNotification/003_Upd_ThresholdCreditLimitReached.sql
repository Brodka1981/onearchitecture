USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_section int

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
                                                                                                        ti informiamo che il tuo account @USERNAME@ ha raggiunto la soglia minima di credito disponibile di € @CREDIT_THRESHOLD@.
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
																						    te informamos que tu cuenta @USERNAME@ ha alcanzado el umbral mínimo de crédito disponible de € @CREDIT_THRESHOLD@. </p> 
                                                                                            <br />
																							<p>¡Recarga ahora tu crédito para no desactivar tus servicios! Puedes hacerlo directamente online eligiendo la modalidad de pago que prefieras. </p>
                                                                                            <br />
																							<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECARGAR AHORA</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>Te recordamos que en caso de que se agote el crédito, tus servicios Cloud serán desactivados hasta que realices una nueva recarga.</p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">¿No has aún activado el servicio de recarga automática?</h3>
																							<p><strong>Con el servicio de recarga automática tienes la posibilidad de recargar automáticamente tu crédito</strong> 
																								a través de la modalidad de pago que prefieras. La configuración es simple: establece el valor umbral mínimo de crédito 
																								a partir del cual se realizará la recarga automática, selecciona el método de pago y el importe de la recarga. De esta manera 
																								<strong>no deberás preocuparte de quedarte sin crédito</strong>, 
																								pero recibirás de todos modos confirmación de la recarga efectuada. Puedes activar y desactivar la recarga automática en cualquier momento desde tu área clientes.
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

																							<p>Dear customer,<br>

                                                                                                your account @USERNAME@ has reached the credit threshold of € @CREDIT_THRESHOLD@. </p> 
                                                                                            <br />
																							<p>Top-up your credit now to make sure your services stay active! You can top-up online using the payment option you prefer. </p>
                                                                                            <br />
                                                                                            <p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">TOP-UP NOW</a></p>
                                                                                            <br />
                                                                                    <!-- -->
                                                                                            <p>We remind you that if your credit runs out your Cloud services will be disabled until your next top-up.</p>
                                                                                            <div style="color:#000; font-size: 14px;">
                                                                                            <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Haven''t activated the automatic top-up service yet?</h3>
                                                                                                    <p><strong>With the automatic top-up service, you can top up your credit automatically</strong> using your preferred payment method. It''s easy to set up: set your minimum threshold for automatic top-up, then choose your payment method and top-up amount. This means <strong>you won''t have to worry about running out of credit again</strong>, but you''ll still get confirmation that the top-up has been successful. You can activate and deactivate automatic top-up at any time in your customer area.</p>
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
																									<p>By signing in with your Aruba username and password, you can open a ticket at any time and send your technical questions straight to our support team.</p>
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

																							<p>Cher(ère) client(e),<br>
																						 nous vous informons que votre compte @USERNAME@ a atteint le seuil de crédit minimum disponible de @CREDIT_THRESHOLD@ €. </p> 
                                                                                            <br />
																							<p>Veuillez recharger votre crédit pour vous assurer que vos services restent actifs! Vous pouvez recharger votre compte en ligne en utilisant le moyen de paiement de votre choix. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-sog&utm_source=comser-898&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECHARGER MAINTENANT</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>Nous vous rappelons que si votre crédit est épuisé, vos services Cloud seront désactivés jusqu''à la prochaine recharge.</p>
																							
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Le service de recharge automatique n''est pas encore actif ?</h3>
																											<p><strong>avec la recharge automatique, vous pouvez recharger votre crédit automatiquement</strong> en choisissant un moyen de paiement. Sa mise en place est simple : définissez le seuil minimum de crédit à atteindre pour activer la recharge automatique, choisissez le moyen de paiement et le montant de la recharge. Ainsi, <strong>ne vous souciez plus du crédit restant</strong>, mais vous recevrez toujours une confirmation de la recharge effectuée. Vous pouvez activer et désactiver la recharge automatique à tout moment depuis votre Espace client.</p>
																									</div>
																									<hr>
																									<div style="color:#000; font-size: 14px;">
																											<p>Vous pouvez mettre en place et changer la limite du crédit à tout moment depuis votre Espace client. Une fois le seuil atteint, vous recevrez un e-mail et un SMS pour vous prévenir que votre crédit est presque épuisé. Rendez-vous dans votre espace client pour définir votre limite de crédit. <br>
		<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus de détails.</p>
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