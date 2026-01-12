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
	SET @notificationTypeId = 80

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud User Activation With Password'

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
		VALUES (@insertedNotificationId, N'CLOUDPASSWORD', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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

	--TECH PANEL URL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_TECH_PANEL_URL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_TECH_PANEL_URL', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_SIGNATURE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_SIGNATURE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_SIGNATURE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--CUSTOMER_CARE_EMAIL
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMER_CARE_EMAIL')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMER_CARE_EMAIL', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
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

																	<p>Estimado Cliente: <br>
																											Gracias por haber elegido los servicios Aruba Cloud. 
	¡Tu primera solicitud de recarga de crédito en Aruba Cloud <span style="padding: 0px;">(solicitud nº. <strong>@ORDERID@</strong>)</span> se ha procesado correctamente! </p><p> A continuación te proporcionamos los datos de tu cuenta Aruba Cloud personal. </p>
																		<h3>Datos de la cuenta Cloud</h3>
																		<p>
																			<span style="padding: 2px;">Nombre de usuario: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Contraseña: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																				<br>
																					<br>
																					</p>
																					<p>Con estas credenciales puedes acceder ahora mismo al <a href="@COMPANY_TECH_PANEL_URL@" style="color: #0397d6; border-bottom: 1px solid #eee;">
																							<strong>Panel de Gestión</strong>
																						</a> y empezar a crear y gestionar, con total autonomía, tus servicios Cloud.</p>


																					<!-- -->

																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<p>El Panel de Gestión será tu área personal a través de la cual podrás: </p>

																							<ul style="font-style:italic;">
																								<li> 
	Activar el servicio Cloud Computing en uno de nuestros data center y crear Máquinas Virtuales o infraestructuras complejas.</li>
																								<li> Gestionar y configurar todos los recursos de tus Cloud Server.</li>
																								<li> Activar y gestionar el servicio Cloud Object Storage para archivar tus datos.</li>
																								<li> Registrar o transferir dominios y habilitar la gestión de las DNS.</li>
																							</ul>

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
																							<p>Para información útil sobre la <a href="http://kb.cloud.it/computing/creare-e-configurare-un-cloud-server.aspx?lang=@USER_LANG@" style="color: #035791;">creación y la gestión de tus Cloud server</a>, <a href="http://kb.cloud.it/object-storage/account-storage.aspx?lang=@USER_LANG@" style="color: #035791;">la activación del servicio Object Storage</a> y el <a href="http://kb.cloud.it/domain-center.aspx?lang=@USER_LANG@" style="color: #035791;">registro de dominios</a> o para asesoramiento especializado, te recomendamos que consultes <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">las guías de Aruba Cloud</a>.
																							</p>
																						</div>
																						<div style="color:#000; font-size: 14px;">
																							<p>Para comprobar el estado de tus solicitudes y el crédito residual: <br>
																								</p><p style="text-align: center;">
																									<table border="0" width="100%" cellspacing="0" cellpadding="0">
																										<tbody>
																											<tr>
																												<td>
																													<table border="0" cellspacing="0" cellpadding="0" align="center">
																														<tbody>
																															<tr>
																																<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																																	<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@CUSTOMER_AREA_LINK@" target="_blank">ACCEDE AL ÁREA CLIENTES</a>
																																</td>
																															</tr>
																														</tbody>
																													</table>
																												</td>
																											</tr>
																										</tbody>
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
	set @TemplateTitle_EN = 'Welcome to Aruba Cloud! Your order has been activated'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '<!DOCTYPE html>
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

																	<p>Dear Customer, <br>
																											 thank you for choosing Aruba Cloud. 
	Your first top-up on Aruba Cloud <span style="padding: 0px;">(order no.  <strong>@ORDERID@</strong>)</span> has been successful! </p><p>  Please find below the details of your Aruba Cloud account. </p>
																		<h3>Cloud account details</h3>
																		<p>
																			<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																				<br>
																					<br>
																					</p>
																					<p>With these details you can access the <a href="@COMPANY_TECH_PANEL_URL@" style="color: #0397d6; border-bottom: 1px solid #eee;">
																							<strong>Control Panel</strong>
																						</a> and start creating and managing your Cloud services.</p>


																					<!-- -->

																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<p>The Control Panel is your very own personal area where you can: </p>

																							<ul style="font-style:italic;">
																								<li> 
	Activate the Cloud Computing service in one of our data centers and create Virtual Machines or complex infrastructures.</li>
																								<li> Manage and configure all your Cloud Server resources.</li>
																								<li> Activate and manage your Cloud Object Storage service to archive your data.</li>
																								<li> Register or transfer domains and enable DNS management.</li>
																							</ul>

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
																							<p>Use the <a href="http://kb.cloud.it/computing.aspx?lang@USER_LANG@" style="color: #035791;">guides</a> in the Aruba Cloud Knowledge Base to find useful information about <a href="http://kb.cloud.it/computing/creare-e-configurare-un-cloud-server.aspx?lang@USER_LANG@" style="color: #035791;">creating and managing your Cloud servers</a>, <a href="http://kb.cloud.it/object-storage/account-storage.aspx?lang@USER_LANG@" style="color: #035791;">activating your Object Storage service</a> and <a href="http://kb.cloud.it/domain-center.aspx?lang@USER_LANG@" style="color: #035791;">registering domains</a> as well as for specialized consultations.
																							</p>
																						</div>
																						<div style="color:#000; font-size: 14px;">
																							<p>To check your orders and your balance: <br>
																								</p><p style="text-align: center;">
																									<table border="0" width="100%" cellspacing="0" cellpadding="0">
																										<tbody>
																											<tr>
																												<td>
																													<table border="0" cellspacing="0" cellpadding="0" align="center">
																														<tbody>
																															<tr>
																																<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																																	<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@CUSTOMER_AREA_LINK@" target="_blank">GO TO THE CUSTOMER AREA</a>
																																</td>
																															</tr>
																														</tbody>
																													</table>
																												</td>
																											</tr>
																										</tbody>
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
	set @TemplateTitle_FR = 'Bienvenue sur Aruba Cloud! Votre commande a été activée'
	
	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = '<!DOCTYPE html>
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

																	<p>Cher client, <br>
																											Merci d''avoir choisi Aruba Cloud. 
	Votre première recharge avec Aruba Cloud <span style="padding: 0px;">(commande n° <strong>@ORDERID@</strong>)</span> a été validée! </p><p> Veuillez trouver les données de connexion à votre compte Aruba Cloud ci-dessous. </p>
																		<h3>Données de connexion au compte Cloud</h3>
																		<p>
																			<span style="padding: 2px;">Nom d''utilisateur: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Mot de passe: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																				<br>
																					<br>
																					</p>
																					<p>Utilisez ces données pour accéder au <a href="@COMPANY_TECH_PANEL_URL@" style="color: #0397d6; border-bottom: 1px solid #eee;">
																							<strong>panneau de configuration</strong>
																						</a> et commencer à créer et à gérer vos services Cloud.</p>


																					<!-- -->

																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<p>Le panneau de configuration est votre espace personnel. Depuis celui-ci, vous pouvez: </p>

																							<ul style="font-style:italic;">
																								<li> 
	Activer le service Computing du Cloud dans un de nos centres de données et créer une machine virtuelle ou des infrastructures complexes.</li>
																								<li> Gérer ou configurer toutes vos ressources des serveurs Cloud.</li>
																								<li> Activer et gérer votre service Cloud Object Storage pour archiver vos données.</li>
																								<li> Enregistrer ou transférer des domaines et activer la gestion des noms de domaine (DNS).</li>
																							</ul>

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
																							<p>Utilisez les <a href="http://kb.cloud.it/computing/creare-e-configurare-un-cloud-server.aspx?lang=@USER_LANG@" style="color: #035791;">guides</a> de la base de connaissance Aruba Cloud    pour trouver des informations utiles au sujet de la <a href="http://kb.cloud.it/object-storage/account-storage.aspx?lang=@USER_LANG@" style="color: #035791;">création et de la gestion de vos serveurs Cloud</a>, <a href="http://kb.cloud.it/domain-center.aspx?lang=@USER_LANG@" style="color: #035791;">l''activation de votre service Object Storage</a>, <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">l''enregistrement de domaines</a>, et les consultations spécialisées.
																							</p>
																						</div>
																						<div style="color:#000; font-size: 14px;">
																							<p>Pour voir vos commandes et votre solde: <br>
																								</p><p style="text-align: center;">
																									<a href="@CUSTOMER_AREA_LINK@" class="button-orange" style="background: #f86313; moz-border-radius: 3px;-webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">VISITER L''ESPACE CLIENT</a>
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
	-------------------- MAIL DEFAULT ------------------
	----------------------------------------------------

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @mailDeliveryChannelID,'Html',@TemplateTitle_EN,@TemplateContent_EN )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_EN,
		       TemplateTitle = @TemplateTitle_EN,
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
