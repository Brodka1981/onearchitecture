USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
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

	DECLARE @smsDeliveryChannelID int
	SET @smsDeliveryChannelID = 2
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')

	----------------------------------------------------------
	----------Customer created-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 51

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Recharge Order Confirmation Mail'

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @NotificationTypeDesc)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@NotificationTypeDesc, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	--USER_LANG
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USER_LANG')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USER_LANG', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_SIGNATURE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_SIGNATURE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_SIGNATURE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_MAIN_WEBSITE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_MAIN_WEBSITE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_MAIN_WEBSITE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	-- Parameters
	--ORDERDATE
	--ORDERID
	--TOTAL
	--TOTALWITHVAT
	
	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = N'Aruba Cloud Conferma ordine ricarica nr: @ORDERID@'
	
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
																<td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
																	<!-- -->

																	<p>Gentile Cliente, <br>
																			ti confermiamo di aver ricevuto l’ordine di ricarica nr: <br> 
																				<span style="padding: 2px;">@ORDERID@</span> di Euro: @TOTAL@ + iva, richiesto in data @ORDERDATE@ per i servizi Cloud. </p>
																			<p>Importo totale dell’ordine <br>
																					Euro: @TOTALWITHVAT@ iva inclusa <br>
																						<br>In caso di primo ordine, a seguito della registrazione del pagamento da parte di Aruba, riceverai un’e-mail contenente i dati di accesso al Pannello di Gestione di Aruba Cloud. 
																						</p>                                                                  
																						<!-- -->
																						<p>&nbsp;</p>
																						<hr>

																							<div style="color:#000; font-size: 14px;">
																								<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Aruba Cloud ti avverte quando il tuo credito sta per terminare! </h3>
																								<p>In ogni momento, attraverso la tua Area Clienti personale accessibile con login e password Aruba, puoi impostare un valore soglia per il tuo credito, superato il quale ti verrà automaticamente inviata un’e-mail ed un SMS per ricordarti che il tuo credito sta per terminare. Imposta subito il valore soglia nella tua Area Clienti. <br>
																										<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.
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
																								<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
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
	-------------------- MAIL ES -----------------------
	----------------------------------------------------

	declare @TemplateTitle_ES nvarchar(max)
	set @TemplateTitle_ES = N'Aruba Cloud Confirmación de la solicitud de recarga nro: @ORDERID@'
	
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
																									<td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
																											<!-- -->
    
																											<p>Estimado Cliente: <br>
																											Te confirmamos que hemos recibido la solicitud de recarga nº: <br> 
			<span style="padding: 2px;">@ORDERID@</span> de Euros: @TOTAL@ + iva, solicitada con fecha @ORDERDATE@ para los servicios Cloud. </p>
   													<p>Importe total de la solicitud <br>
    													Euro: @TOTALWITHVAT@ IVA incluido <br>
    													<br>En caso de primera solicitud, después del registro del pago por parte de Aruba, recibirás un correo electrónico que contiene los datos de acceso al Panel de Gestión de Aruba Cloud. 
    													</p>                                                                  
																											<!-- -->
																											<p>&nbsp;</p>
																											<hr>
                                                    
																											<div style="color:#000; font-size: 14px;">
																											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">¡Aruba Cloud te avisa cuando tu crédito está a punto de agotarse! </h3>
																													<p>En cualquier momento, a través de tu Área Clientes personal a la que puedes acceder con el login y la contraseña de Aruba, puedes configurar un valor umbral para tu crédito, una vez superado se te enviará automáticamente un correo electrónico y un SMS para recordarte que tu crédito está a punto de agotarse. Configura ahora el valor umbral en tu Área Clientes. <br>
			<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Haz clic aquí</a> para más  detalles.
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
																											<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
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
	</body></html>
	'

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
	
	----------------------------------------------------
	-------------------- MAIL EN -----------------------
	----------------------------------------------------

	declare @TemplateTitle_EN nvarchar(max)
	set @TemplateTitle_EN = N'Aruba Cloud Confirmation top-up order no.: @ORDERID@'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = N'<!DOCTYPE html>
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
																									<td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
																											<!-- -->
    
																											<p>Dear Customer, <br>
																											we have received your top-up order no.: <br> 
			<span style="padding: 2px;">@ORDERID@</span> for: @TOTAL@ Euro + VAT, requested on @ORDERDATE@  for Cloud services. </p>
   													<p>Total order value <br>
	Euro: @TOTALWITHVAT@ including VAT <br>
	<br>
	For your first order, once Aruba has processed your payment, you will receive an email with your login details for the Aruba Cloud Control Panel. 
    													</p>                                                                  
																											<!-- -->
																											<p>&nbsp;</p>
																											<hr>
                                                    
																											<div style="color:#000; font-size: 14px;">
																											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Aruba Cloud will tell you when your credit is about to run out! </h3>
																													<p>You can log into your Customer Area using your username and password at any time to set a credit limit so that if this limit is exceeded, you will automatically receive an email and a text message to remind you that your credit is about to run out. Set your credit limit now in your Customer Area. <br>
			<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Click here</a> for more details.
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
																											<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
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
	</body></html>
	'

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
	-------------------- MAIL FR -----------------------
	----------------------------------------------------

	declare @TemplateTitle_FR nvarchar(max)
	set @TemplateTitle_FR = N'Confirmation de la demande de recharge Aruba Cloud n° @ORDERID@'
	
	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = N'<!DOCTYPE html>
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
																									<td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
																											<!-- -->
    
																											<p>Cher client, <br>
																											Nous avons reçu votre commande de recharge n°: <br> 
    													<span style="padding: 2px;">@ORDERID@</span> d''une valeur de @TOTAL@ euros + TVA, effectuée sur @ORDERDATE@ pour les services Cloud. </p>
   													<p>Valeur totale de la commande <br>
    													@TOTALWITHVAT@ euros TVA comprise <br>
    													<br>Une fois que le paiement de votre première commande aura été traité par Aruba, vous recevrez un e-mail avec vos informations de connexion pour le panneau de configuration Aruba Cloud. 
    													</p>                                                                  
																											<!-- -->
																											<p>&nbsp;</p>
																											<hr>
                                                    
																											<div style="color:#000; font-size: 14px;">
																											<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Aruba Cloud vous préviendra lorsque votre crédit arrive à épuisement! </h3>
																													<p>Vous pouvez vous connecter à votre espace client avec votre nom d''utilisateur et votre mot de passe afin de définir une limite de crédit et de recevoir un message SMS pour vous prévenir lorsque votre crédit atteint cette limite. Rendez-vous dans votre espace client pour définir votre limite de crédit. <br>
			<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus d''informations.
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
																											<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;"><br>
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
	</body></html>
	'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_FR AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_FR, @mailDeliveryChannelID,'Html',@TemplateTitle_FR,@TemplateContent_FR )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_FR,
		       TemplateTitle = @TemplateTitle_FR,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_FR
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

	----------------------------------------------------
	-------------------- MAIL DEF -----------------------
	----------------------------------------------------

	declare @TemplateTitle_DEF nvarchar(max)
	set @TemplateTitle_DEF = @TemplateTitle_EN
	
	declare @TemplateContent_DEF nvarchar(max)
	set @TemplateContent_DEF = @TemplateContent_EN

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_DEF,@TemplateContent_DEF )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEF,
		       TemplateTitle = @TemplateTitle_DEF,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @mailDeliveryChannelID
	END

GO	
COMMIT
GO
