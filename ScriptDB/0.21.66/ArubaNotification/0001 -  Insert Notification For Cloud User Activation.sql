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
	----------Cloud User Activation-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 79

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud User Activation'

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
	
	-- Parameters
	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--USERNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--CLOUDPASSWORD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CLOUDPASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CLOUDPASSWORD', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END
	
	--TECH PANEL URL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_TECH_PANEL_URL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_TECH_PANEL_URL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--CUSTOMER AREA LINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMER_AREA_LINK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMER_AREA_LINK', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--USER_LANG
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USER_LANG')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USER_LANG', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--CUSTOMER_CARE_EMAIL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMER_CARE_EMAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMER_CARE_EMAIL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Benvenuto su Aruba Cloud! Il tuo ordine è stato attivato'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '<!DOCTYPE html>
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
																<td style="padding:15px 0"/>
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
																											grazie per aver scelto i servizi Aruba Cloud. 
	Il tuo primo ordine di ricarica del credito su Aruba Cloud <span style="padding: 0px;">(ordine nr. <strong>@ORDERID@</strong>)</span> è stato processato correttamente! </p><p> Di seguito ti forniamo i dati del tuo account Aruba Cloud personale. </p>
																		<h3>Dati account Cloud</h3>
																		<p>
																			<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																				<br>
																					<br>
																					</p>
																					<p>Con queste credenziali puoi accedere subito al <a href="@COMPANY_TECH_PANEL_URL@" style="color: #0397d6; border-bottom: 1px solid #eee;">
																							<strong>Pannello di Gestione</strong>
																						</a> e iniziare a creare e gestire in completa autonomia i tuoi servizi Cloud.</p>


																					<!-- -->

																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<p>Il Pannello di Gestione sarà la tua area personale attraverso la quale potrai: </p>

																							<ul style="font-style:italic;">
																								<li> 
	Attivare il servizio Cloud Computing in uno dei nostri data center e creare Virtual Machine o infrastrutture complesse.</li>
																								<li> Gestire e configurare tutte le risorse dei tuoi Cloud Server.</li>
																								<li> Attivare e gestire il servizio Cloud Object Storage per l''archiviazione dei tuoi dati.</li>
																								<li> Registrare o trasferire domini e abilitare la gestione del DNS.</li>
																							</ul>

																							<p style="text-align: center;">
																								<table width="100%" border="0" cellspacing="0" cellpadding="0">
																									<tr>
																										<td>
																											<table border="0" cellspacing="0" cellpadding="0" align="center">
																												<tr>
																													<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																														<a href="@COMPANY_TECH_PANEL_URL@" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">ACCEDI AL PANNELLO</a>
																													</td>
																												</tr>
																											</table>
																										</td>
																									</tr>
																								</table>
																							</p>
																							<p>Per informazioni utili sulla <a href="http://kb.cloud.it/computing/creare-e-configurare-un-cloud-server.aspx?lang=@USER_LANG@" style="color: #035791;">creazione e la gestione dei tuoi Cloud server</a>, <a href="http://kb.cloud.it/object-storage/account-storage.aspx?lang=@USER_LANG@" style="color: #035791;">l''attivazione del servizio Object Storage</a> e la <a href="http://kb.cloud.it/domain-center.aspx?lang=@USER_LANG@" style="color: #035791;">registrazione di domini</a> o per consulenze specializzate, ti consigliamo di consultare <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">le guide di Aruba Cloud</a>.
																							</p>
																						</div>
																						<div style="color:#000; font-size: 14px;">
																							<p>Per controllare lo stato dei tuoi ordini ed il credito residuo: <br>
																								</p><p style="text-align: center;">
																									<table width="100%" border="0" cellspacing="0" cellpadding="0">
																										<tr>
																											<td>
																												<table border="0" cellspacing="0" cellpadding="0" align="center">
																													<tr>
																														<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																															<a href="@CUSTOMER_AREA_LINK@" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">ACCEDI ALL''AREA CLIENTI</a>
																														</td>
																													</tr>
																												</table>
																											</td>
																										</tr>
																									</table>
																								</p>
																							</div>
																							<!-- -->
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
																							<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;">
																								<br>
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
													</body>
												</html>'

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
	set @TemplateTitle_ES = 'Bienvenido a Aruba Cloud! Tu solicitud ha sido activada'
	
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
																<td style="padding:15px 0"/>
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

																	<p> Estimado Cliente: <br>
																											¡Te confirmamos que tu primera solicitud <span style="padding: 0px;">(solicitud nº. <strong>@ORDERID@</strong>)</span> en Aruba Cloud ha sido procesada correctamente!<br>
																				<br>

																											A continuación indicamos las credenciales que te permiten acceder al <a href="@COMPANY_TECH_PANEL_URL@" style="color: #035791;">
																						<strong>Panel de Gestión</strong>
																					</a> de tu cuenta Aruba Cloud</p>

																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Tu cuenta Aruba Cloud</h3>
																				<p>
																					<span style="padding: 2px;">Nombre de usuario: <strong>@USERNAME@</strong>
																					</span>
																				</p> <p>Se te ha enviado la contraseña a través de SMS al número de móvil indicado en el momento del registro*</p> <p style="font-size:13px;">
																					<em>*Podrás recuperar y/o modificar la contraseña, comprobar el estado de tus solicitudes y el crédito residual accediendo al <a href="@CUSTOMER_AREA_LINK@" style="color: #035791;">Área Clientes</a>
																					</em>
																					<br>
																						<br>
																						</p> 
																						<!-- -->
																						<p style="text-align: center;">
																							<table border="0" width="100%" cellspacing="0" cellpadding="0">
																								<tbody>
																									<tr>
																										<td>
																											<table border="0" cellspacing="0" cellpadding="0" align="center">
																												<tbody>
																													<tr>
																														<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																															<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@COMPANY_TECH_PANEL_URL@" target="_blank">ACCEDE AL PANEL</a>
																														</td>
																													</tr>
																												</tbody>
																											</table>
																										</td>
																									</tr>
																								</tbody>
																							</table>
																						</p>
																						<!-- -->
																						<p>&nbsp;</p>
																						<hr>
																							<div style="color:#000; font-size: 14px;">
																								<p>Para información útil sobre la creación y la gestión de tus Cloud server, la activación del servicio Object Storage y el registro de dominios o para asesoramiento especializado, te recomendamos que consultes <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">las guías de Aruba Cloud</a>
																								</p>



																								<p>
																									<em>Te informamos que, con el fin de garantizar la máxima seguridad y las mejores prestaciones a nuestros clientes así como comprobar cualquier uso fraudulento de los servicios Cloud, se ha introducido <strong>un límite de 30 Cloud Server que se pueden ser activados por cada usuario</strong>.
	En cualquier momento podrás solicitar la activación de otros Cloud Server escribiendo a <a href="mailto:@CUSTOMER_CARE_EMAIL@" style="color: #035791;">Customer Care</a>
																									</em>.</p>
																							</div>
																							<p>
	Te agradecemos que hayas elegido los servicios Cloud de Aruba.
																							</p>
																							<!-- -->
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
																							<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;">
																								<br>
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
													</body>
												</html>'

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
	set @TemplateTitle_EN = N'Welcome to Aruba Cloud! Your order has been activated'
	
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
																	<img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Cloud Aruba">
																	</a>
																</td>
																<td style="padding:15px 0"/>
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

																	<p> Dear Customer, <br>
																											your first order <span style="padding: 0px;">(order no. <strong>@ORDERID@</strong>)</span> with Aruba Cloud has been successful!<br>
																				<br>

																											Please find below the details you will need to sign into your Aruba Cloud account <a href="@COMPANY_TECH_PANEL_URL@" style="color: #035791;">
																						<strong>Control Panel</strong>
																					</a>
																				</p>

																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Your Aruba Cloud account</h3>
																				<p>
																					<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																					</span>
																				</p> <p>Your password has been sent by text message to the mobile number provided when you registered*</p> <p style="font-size:13px;">
																					<em>*You can recover and/or edit the password, check your orders and your balance by visiting your <a href="@CUSTOMER_AREA_LINK@" style="color: #035791;">Customer Area</a>
																					</em>.<br>
																						<br>
																						</p> 
																						<!-- -->
																						<p style="text-align: center;">
																							<table border="0" width="100%" cellspacing="0" cellpadding="0">
																								<tbody>
																									<tr>
																										<td>
																											<table border="0" cellspacing="0" cellpadding="0" align="center">
																												<tbody>
																													<tr>
																														<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																															<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@COMPANY_TECH_PANEL_URL@" target="_blank">GO TO CONTROL PANEL</a>
																														</td>
																													</tr>
																												</tbody>
																											</table>
																										</td>
																									</tr>
																								</tbody>
																							</table>
																						</p>
																						<!-- -->
																						<p>&nbsp;</p>
																						<hr>
																							<div style="color:#000; font-size: 14px;">
																								<p>Use the <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">guides</a> in the Aruba Cloud Knowledge Base to find useful information about creating and managing your Cloud servers, activating your Object Storage service and registering domains as well as for specialized consultations.</p>



																								<p>
																									<em>In order to guarantee the utmost security and the best possible services for our customers, as well as to prevent the fraudulent use of our Cloud services, we have introduced <strong>a limit whereby no more than 30 Cloud Servers can be activated for each user</strong>.
	You can activate more Cloud Servers at any time simply by writing to our <a href="mailto:@CUSTOMER_CARE_EMAIL@" style="color: #035791;">Customer Care</a>
																									</em> team.</p>
																							</div>
																							<p>
	Thank you for choosing Aruba Cloud services.
																							</p>
																							<!-- -->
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
																							<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;">
																								<br>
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
													</body>
												</html>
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
	set @TemplateTitle_FR = N'Bienvenue sur Aruba Cloud! Votre commande a été activée'
	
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
																<td style="padding:15px 0"/>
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

																	<p> Cher client, <br>
																											Votre première commande <span style="padding: 0px;">(commande n° <strong>@ORDERID@</strong>)</span> avec Aruba Cloud a été validée!<br>
																				<br>

																											Veuillez trouver ci-dessous les informations dont vous aurez besoin pour vous connecter au <a href="@COMPANY_TECH_PANEL_URL@" style="color: #035791;">
																						<strong>panneau de configuration</strong>
																					</a> de votre compte Aruba Cloud</p>

																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Votre compte Aruba Cloud</h3>
																				<p>
																					<span style="padding: 2px;">Nom d''utilisateur: <strong>@USERNAME@</strong>
																					</span>
																				</p> <p>Votre mot de passe vous a été envoyé par SMS au numéro de téléphone que vous avez fourni lors de votre inscription*</p> <p style="font-size:13px;">
																					<em>*Vous pouvez récupérer et/ou modifier le mot de passe, voir vos commandes et votre solde en visitant votre <a href="@CUSTOMER_AREA_LINK@" style="color: #035791;">espace client</a>
																					</em>
																					<br>
																						<br>
																						</p> 
																						<!-- -->
																						<p style="text-align: center;">
																							<!-- -->
																							<table width="100%" border="0" cellspacing="0" cellpadding="0">
																								<tr>
																									<td>
																										<table border="0" cellspacing="0" cellpadding="0" align="center">
																											<tr>
																												<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																													<a href="@COMPANY_TECH_PANEL_URL@" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">ALLER AU PANNEAU DE CONFIGURATION</a>
																												</td>
																											</tr>
																										</table>
																									</td>
																								</tr>
																							</table>
																							<!-- -->
																						</p>
																						<!-- -->
																						<p>&nbsp;</p>
																						<hr>
																							<div style="color:#000; font-size: 14px;">
																								<p>Utilisez les <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">guides</a> de la base de connaissance Aruba Cloud  pour trouver des informations utiles au sujet de la création et de la gestion de vos serveurs Cloud, l''activation de votre service Object Storage, l''enregistrement de domaines, et les consultations spécialisées.</p>



																								<p>
																									<em>Afin de garantir un niveau de sécurité maximum et les meilleurs services possibles pour nos clients, et afin d''empêcher une utilisation frauduleuse des services du Cloud, nous avons introduit <strong>une limite de 30 serveurs Cloud activés pour chaque utilisateur</strong>.
	Vous pouvez activer plus de serveurs Cloud si vous le souhaitez en écrivant à notre équipe du <a href="mailto:@CUSTOMER_CARE_EMAIL@" style="color: #035791;">service clientèle</a>
																									</em>.</p>
																							</div>
																							<p>
	Merci d''avoir choisi les services Aruba Cloud.
																							</p>
																							<!-- -->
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
																							<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="Aruba Group" style="vertical-align: middle;">
																								<br>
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
													</body>
												</html>'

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
	-------------------- MAIL DEFAULT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_Default nvarchar(max)
	set @TemplateTitle_Default = @TemplateTitle_EN
	
	declare @TemplateContent_Default nvarchar(max)
	set @TemplateContent_Default = @TemplateContent_EN

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_Default,@TemplateContent_Default )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_Default,
		       TemplateTitle = @TemplateTitle_Default,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS DEFAULT ---------------------
	----------------------------------------------------
	
	declare @SmsTemplateTitle_DEFAULT nvarchar(max)
	set @SmsTemplateTitle_DEFAULT = N'SMS send Cloud Password Activation'

	declare @SmsTemplateContent_DEFAULT nvarchar(max)
	set @SmsTemplateContent_DEFAULT = N'Aruba Cloud Password: @CLOUDPASSWORD@'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_DEFAULT,@SmsTemplateContent_DEFAULT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @SmsTemplateContent_DEFAULT,
		       TemplateTitle = @SmsTemplateTitle_DEFAULT,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS IT ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_IT nvarchar(max)
	set @SmsTemplateTitle_IT = N'SMS send Cloud Password Activation'

	declare @SmsTemplateContent_IT nvarchar(max)
	set @SmsTemplateContent_IT = N'Aruba Cloud Password: @CLOUDPASSWORD@'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_IT,@SmsTemplateContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @SmsTemplateContent_IT,
		       TemplateTitle = @SmsTemplateTitle_IT,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS EN ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_EN nvarchar(max)
	set @SmsTemplateTitle_EN = N'SMS send Cloud Password Activation'

	declare @SmsTemplateContent_EN nvarchar(max)
	set @SmsTemplateContent_EN = N'Aruba Cloud Password: @CLOUDPASSWORD@'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_EN AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_EN, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_EN,@SmsTemplateContent_EN )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @SmsTemplateContent_EN,
		       TemplateTitle = @SmsTemplateTitle_EN,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS FR ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_FR nvarchar(max)
	set @SmsTemplateTitle_FR = N'SMS send Cloud Password Activation'

	declare @SmsTemplateContent_FR nvarchar(max)
	set @SmsTemplateContent_FR = N'Mot de passe Aruba Cloud: @CLOUDPASSWORD@'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_FR AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_FR, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_FR,@SmsTemplateContent_FR )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @SmsTemplateContent_FR,
		       TemplateTitle = @SmsTemplateTitle_FR,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_FR
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS ES ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_ES nvarchar(max)
	set @SmsTemplateTitle_ES = N'SMS send Cloud Password Activation'

	declare @SmsTemplateContent_ES nvarchar(max)
	set @SmsTemplateContent_ES = N'Aruba Cloud Contraseña @CLOUDPASSWORD@'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_ES AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_ES, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_ES,@SmsTemplateContent_ES )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @SmsTemplateContent_ES,
		       TemplateTitle = @SmsTemplateTitle_ES,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES
		   AND [ChannelID] =  @smsDeliveryChannelID
	END

GO	
COMMIT
GO
