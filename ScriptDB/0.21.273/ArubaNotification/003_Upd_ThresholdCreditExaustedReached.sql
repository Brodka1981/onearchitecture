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
	SET @notificationTypeId = 88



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
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'AUTORECHARGE_ENABLED')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'AUTORECHARGE_ENABLED', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USER_LANG')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USER_LANG', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, NULL, NULL)
	END
	
	--ISSUE_DATE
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
																								{AUTORECHARGE_ENABLED=false}
                                                                                                il credito associato all’account @USERNAME@ è esaurito il @ISSUE_DATE@ alle @ISSUE_TIME@ e i servizi associati a tale account sono stati disattivati.</p> 
                                                                                            <br />
																							<p>Ricarica subito il credito e potrai riattivare i tuoi servizi! Puoi farlo direttamente online scegliendo la modalità di pagamento che preferisci. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RICARICA ORA</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>&nbsp;</p>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Non hai ancora attivato il servizio di autoricarica? </h3>
                                                                                                    <p><strong>Con il servizio di autoricarica hai la possibilità di ricaricare automaticamente il tuo credito</strong> 
                                                                                                        attraverso la modalità di pagamento che preferisci. Impostarla è semplice: stabilisci la soglia minima di credito raggiunta la quale avverrà l’autoricarica, scegli il metodo di pagamento e l’importo della ricarica.
                                                                                                        <strong>In questo modo non dovrai più preoccuparti di restare senza credito</strong>, ma riceverai comunque una conferma dell’avvenuta ricarica. Puoi attivare e disattivare l’autoricarica in qualsiasi momento dalla tua area clienti. 
                                                                                                        </p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Riattivazione dei servizi e monitoraggio degli ordini</h3>
																									<p>Appena il credito Cloud sarà ricaricato, potrai riattivare i tuoi servizi accedendo al Pannello di Gestione Cloud con il tuo account ARU e relativa password.</p>
																							</div>
																							<!-- -->									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Importante </h3>
																									<p>Ti ricordiamo che trascorsi sette giorni dalla fine del credito senza che sia stato effettuato alcun ordine di ricarica, i Cloud Server saranno automaticamente archiviati e tutte le risorse di rete disconnesse. 
                                                                                                            Dopo dieci giorni dall’archiviazione, se ancora non è stata effettuata alcuna ricarica, tutti i Cloud Server e le risorse acquistate verranno definitivamente cancellate.
                                                                                                    </p>
																							</div>
																							{/AUTORECHARGE_ENABLED}
																							{AUTORECHARGE_ENABLED=true}
																							a causa del tuo ultimo addebito, il credito associato all’account @USERNAME@ è esaurito il @ISSUE_DATE@ alle @ISSUE_TIME@.</p> 
																							
																							<!-- -->
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La procedura di autoricarica è già stata attivata</h3>
																									<p>Riceverai una mail di conferma non appena la tua ricarica sarà stata effettuata.</p>
																									<p>Ti ricordiamo che all''interno della tua Area Clienti potrai gestire tutte le impostazioni della ricarica automatica.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Nel caso cui l’operazione di autoricarica non dovesse andare a buon fine (perché, ad esempio, la tua carta di credito è scaduta o il tuo credito PayPal è insufficiente), riceverai un’apposita comunicazione. Il tal caso, dovrai provvedere a ricaricare il tuo credito manualmente per evitare che, ad esaurimento del credito, i tuoi servizi Cloud vengano disattivati fino a quando non effettuerai una nuova ricarica.</p>
																							</div>
																							<!-- -->
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<div style="color:#000; font-size: 14px;">
																									<p>In ogni momento, attraverso la tua Area Clienti personale, puoi impostare e modificare il valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare. Imposta subito il valore soglia nella tua Area Clienti.  <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.</p>
																							</div>

																							</div>
																							{/AUTORECHARGE_ENABLED}
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il Customer Care Cloud al tuo servizio</h3>
																									<p>IAutenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.</p>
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
                                                    <span>Copyright ©2016 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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
																								{AUTORECHARGE_ENABLED=false}
																						 el crédito asociado a la cuenta @USERNAME@ se ha agotado el @ISSUE_DATE@ a las @ISSUE_TIME@ y los servicios asociados a dicha cuenta han sido desactivados.</p> 
	                                                                                            <br />
																						<p>¡Recarga ahora el crédito y podrás volver a activar tus servicios! Puedes hacerlo directamente online eligiendo la modalidad de pago que prefieras. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECARGAR AHORA</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>&nbsp;</p>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">¿No has aún activado el servicio de recarga automática? </h3>
																									<p><strong>Con el servicio de recarga automática tienes la posibilidad de recargar automáticamente tu crédito</strong> a través de la modalidad de pago que prefieras. La configuración es simple: establece el valor umbral mínimo de crédito a partir del cual se realizará la recarga automática, selecciona el método de pago y el importe de la recarga. <strong>De esta manera no deberás preocuparte de quedarte sin crédito</strong>, pero recibirás de todos modos confirmación de la recarga efectuada. Puedes activar y desactivar la recarga automática en cualquier momento desde tu área clientes.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Reactivación de los servicios y monitorización de las solicitudes </h3>
																									<p>Una vez que el crédito Cloud se haya recargado, podrás volver a activar tus servicios accediendo al Panel de Gestión Cloud con tu cuenta ARU y la contraseña correspondiente. </p>
																							</div>
																							<!-- -->									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Importante </h3>
																									<p>Te recordamos que una vez transcurridos siete días desde que se ha agotado el crédito sin que se haya realizado ninguna solicitud de recarga, los Cloud Server se archivarán automáticamente y todos los recursos de red serán desconectados. <br>
Tras diez días desde el archivo, si aún no se ha realizado alguna recarga, todos los Cloud Server y los recursos adquiridos serán eliminados definitivamente.</p>

																							</div>
																							{/AUTORECHARGE_ENABLED}
																							{AUTORECHARGE_ENABLED=true}
																							a raíz del último débito efectuado, el crédito asociado la cuenta @USERNAME@ resulta agotado el @ISSUE_DATE@ a las @ISSUE_TIME@.</p> 
																							
																							<!-- -->
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">El procedimiento de recarga automática resulta ya activado </h3>
																									<p>Recibirás un correo electrónico de confirmación una vez que tu recarga haya sido efectuada.</p>
																									<p>Te recordamos que dentro de tu Área Clientes podrás gestionar la configuración de la recarga automática.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>En el caso que el pago automático a través del servicio de recarga automática no tuviera éxito (porque, a modo de ejemplo, tu tarjeta de crédito hubiera vencido o tu crédito PayPal fuese insuficiente), recibirás una notificación. En dicho caso, deberás proceder a recargar tu crédito manualmente para evitar que, cuando éste se agote, tus servicios Cloud sean desactivados hasta que realices una nueva recarga.</p>
																							</div>
																							<!-- -->
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<div style="color:#000; font-size: 14px;">
																									<p>En cualquier momento, a través de tu Área Clientes personal, puedes configurar y modificar el valor de umbral para tu crédito, el cual una vez superado se te enviará automáticamente un correo electrónico y un SMS para recordarte que tu crédito está a punto de agotarse. Configura ahora el valor de umbral en tu Área Clientes. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Haz clic aquí</a> para más detalles.</p>
																							</div>

																							</div>
																							{/AUTORECHARGE_ENABLED}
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
																							{AUTORECHARGE_ENABLED=false}
																						The credit for the account @USERNAME@ has run out on the @ISSUE_DATE@ at @ISSUE_TIME@, and the services associated with this account have been deactivated.</p> 
                                                                                            <br />
																							<p>Top-up your credit now and reactivate your services! You can top-up online using the payment option you prefer. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">TOP-UP NOW</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>&nbsp;</p>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Haven''t activated the automatic top-up service yet? </h3>
																									<p><strong>With the automatic top-up service, you can top up your credit automatically</strong> using your preferred payment method. It''s easy to set up: set your minimum threshold for automatic top-up, then choose your payment method and top-up amount. <strong>This means you won''t have to worry about running out of credit again</strong>, but you''ll still get confirmation that the top-up has been successful. You can activate and deactivate automatic top-up at any time in your customer area.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Reactivate your services and monitor orders </h3>
																									<p>Once your Cloud credit has been topped up, you will be able to reactivate your services by entering the Cloud Control Panel with your ARU username and password. </p>
																							</div>
																							<!-- -->									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Important </h3>
																									<p>We remind you that if you have not topped up within seven days after your credit has run out, the Cloud Servers will automatically be archived and all the network resources will be disconnected. <br>
If, ten days after archiving, your credit has still not been topped up, all your Cloud Servers and resources will be permanently cancelled.</p>

																							</div>
																							{/AUTORECHARGE_ENABLED}
																							{AUTORECHARGE_ENABLED=true}
																							Due to your latest payment, the credit for the account @USERNAME@ has now run out on the @ISSUE_DATE@ at @ISSUE_TIME@.</p> 
																							
																							<!-- -->
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Automatic top-up has already been activated </h3>
																									<p>You will receive a confirmation email as soon as your top-up has been successful.</p>
																									<p>We would like to remind you that you can manage all the settings for automatic top-up from your Customer Area.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>You will receive a message if the automatic top-up has not been successful (if your credit card has expired or you do not have enough PayPal credit, for example). If this happens, you will need to top up your credit manually; otherwise, when your credit runs out, your Cloud services will be deactivated until you next top up.</p>
																							</div>
																							<!-- -->
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<div style="color:#000; font-size: 14px;">
																									<p>You can set a different threshold at any time from your Customer Area so that if this limit is exceeded, you will automatically receive an email and a text message to remind you that your credit is about to run out. Set your threshold now in your Customer Area. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Click here</a> for further details.</p>
																							</div>

																							</div>

																							{/AUTORECHARGE_ENABLED}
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
                                                    <span>Copyright ©2017 Aruba S.p.A.- Vat no. 01573850516 - All rights reserved - </span>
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
																						    {AUTORECHARGE_ENABLED=false}
																						 le crédit lié au compte @USERNAME@ est épuisé le @ISSUE_DATE@ à @ISSUE_TIME@ heures et les services associés à ce compte ont été désactivés.</p> 
                                                                                            <br />
																							<p>Veuillez recharger votre crédit dès maintenant pour réactiver vos services! Vous pouvez recharger directement en ligne en utilisant le moyen de paiement de votre choix. </p>
                                                                                            <br />
																									<p style="text-align: center;"><a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">RECHARGER MAINTENANT</a></p>
                                                                                            <br />
																							<!-- -->
																							<p>&nbsp;</p>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Le service de recharge automatique n''est pas encore actif ? </h3>
																									<p><strong>avec la recharge automatique, vous pouvez recharger votre crédit automatiquement</strong> en choisissant un moyen de paiement. Sa mise en place est simple : définissez le seuil minimum de crédit à atteindre pour activer la recharge automatique, choisissez le moyen de paiement et le montant de la recharge. Ainsi, <strong>ne vous souciez plus du crédit restant</strong>, mais vous recevrez toujours une confirmation de la recharge effectuée. Vous pouvez activer et désactiver la recharge automatique à tout moment depuis votre espace client.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Réactivez vos services et gérez vos commandes </h3>
																									<p>Une fois la recharge effectuée, vous pouvez réactiver vos services en vous connectant au panneau de gestion Cloud avec vos identifiants ARU. </p>
																							</div>
																							<!-- -->									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Important </h3>
																									<p>Veuillez noter que si vous n''avez pas effectué de recharge dans les sept jours après l''épuisement de votre crédit, les serveurs Cloud seront automatiquement archivés, et toutes les ressources du réseau seront déconnectées. <br>
Dix jours après le stockage, si aucune recharge n''est effectuée, tous les serveurs Cloud et les ressources achetées seront définitivement supprimés.</p>

																							</div>
																							{/AUTORECHARGE_ENABLED}	
																							{AUTORECHARGE_ENABLED=true}
																							suite au dernier prélèvement, le crédit associé au compte @USERNAME@ est épuisé le @ISSUE_DATE@ à @ISSUE_TIME@ heures.</p> 
																							
																							<!-- -->
																							<div style="color:#000; font-size: 14px;">
																									<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">La procédure de recharge automatique a déjà été activée </h3>
																									<p>Vous recevrez un e-mail de confirmation dès que votre recharge aura été effectuée.</p>
																									<p>Nous vous rappelons que depuis votre Espace client vous pouvez gérer toutes les options de la recharge automatique.</p>

																							</div>
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>Si l''opération de recharge automatique ne peut être effectuée (par exemple parce que votre carte bancaire a expiré ou que votre disponibilité sur PayPal est insuffisante), nous vous avertirons par e-mail. Dans ce cas, vous devrez recharger votre crédit manuellement afin d’éviter qu''à l''épuisement du crédit, vos services Cloud soient désactivés jusqu''à ce que vous fassiez une nouvelle recharge.</p>
																							</div>
																							<!-- -->
									
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<div style="color:#000; font-size: 14px;">
																									<p>Vous pouvez à tout moment changer la limite du crédit depuis votre Espace client. Une fois le seuil atteint, vous recevrez un e-mail et un SMS pour vous prévenir lorsque votre crédit arrive à épuisement. Définissez la limite depuis votre Espace client. <br>
<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus de détails.</p>
																							</div>

																							</div>
																							{/AUTORECHARGE_ENABLED}
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service client Cloud à votre service</h3>
																									<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pouvez à tout moment ouvrir un ticket et envoyer vos questions techniques directement à notre équipe spécialisée.</p>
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