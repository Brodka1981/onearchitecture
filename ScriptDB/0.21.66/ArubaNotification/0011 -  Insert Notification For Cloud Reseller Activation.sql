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
	SET @notificationTypeId = 86

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Reseller Activation'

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

	--BUSINESSNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'BUSINESSNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'BUSINESSNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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

	--LOGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_CART_LINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_CART_LINK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_CART_LINK', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_SIGNATURE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_SIGNATURE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_SIGNATURE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--USER_LANG
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USER_LANG')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USER_LANG', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = N'Conferma Attivazione Partner'
	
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

																	<p>Gentile @BUSINESSNAME@,<br>
																							 Le confermiamo la registrazione in qualità di Partner sulla Login @LOGIN@ e le inviamo di seguito i dati riepilogativi per l''accesso al Pannello Partner e per la gestione del credito.</p> 
																	<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">ACCESSO PANNELLO PARTNER:</h3>
																	<p>
																		<span style="padding: 2px;">Indirizzo: <strong>http://admin.partner.cloud.it</strong>
																		</span>
																		<br>
																			<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																				</span>
																			</p>
																			<!-- -->
																			<p>&nbsp;</p>
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">RICARICA CREDITO:</h3>
																					<p>Sarà possibile effettuare le ricariche alla pagina <a href="@COMPANY_CART_LINK@/?utm_campaign=attiv-res&utm_source=comser-893&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> ed impostare il valore di soglia minima per essere avvisato quando il credito starà per terminare. <br>
																							<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Clicca qui</a> per ulteriori dettagli.</p>
																					</div>
																					<!-- -->
																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il Customer Care Cloud al tuo servizio</h3>
																							<p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.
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
	set @TemplateTitle_ES = N'Confirmación de Activación Socio'
	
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

																	<p>Estimada @BUSINESSNAME@:<br>
																							 Le confirmamos el registro como Partner en el Login @LOGIN@ y a continuación le enviamos un resumen de los datos para el acceso al Panel Partner y para la gestión del crédito.</p> 
																		<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">ACCESO AL PANEL PARTNER:</h3>
																		<p>
																			<span style="padding: 2px;">Dirección: <strong>http://admin.partner.cloud.it</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Nombre de usuario: <strong>@USERNAME@</strong>
																				</span>
																				<br>
																					<span style="padding: 2px;">Contraseña: <strong>@CLOUDPASSWORD@</strong>
																					</span>
																				</p>
																				<!-- -->
																				<p>&nbsp;</p>
																				<hr>

																					<div style="color:#000; font-size: 14px;">
																						<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">RECARGAR CRÉDITO:</h3>
																						<p>Será posible realizar las recargas en la página <a href="@COMPANY_CART_LINK@/?utm_campaign=attiv-res&utm_source=comser-893&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> y configurar el valor de umbral mínimo para ser avisado cuando el crédito esté a punto de agotarse. <br>
																								<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Haz clic aquí</a> para más detalles.</p>
																						</div>
																						<!-- -->
																						<hr>

																							<div style="color:#000; font-size: 14px;">
																								<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">El Customer Care Cloud a tu servicio</h3>
																								<p>Iniciando sesión con el login y la contraseña de Aruba, en cualquier momento podrás abrir un ticket y enviar tus solicitudes técnicas directamente al departamento de competencia.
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
	set @TemplateTitle_EN = N'Confirmation of Partner Activation'
	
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

																	<p>Dear @BUSINESSNAME@,<br>
																							 We confirm your registration as a Partner with username @LOGIN@. Please find below a summary of the information you need to access the Partner Panel and manage your credit.</p> 
																		<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">PARTNER PANEL ACCESS:</h3>
																		<p>
																			<span style="padding: 2px;">Address: <strong>http://admin.partner.cloud.it</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Username: <strong>@USERNAME@</strong>
																				</span>
																				<br>
																					<span style="padding: 2px;">Password: <strong>@CLOUDPASSWORD@</strong>
																					</span>
																				</p>
																				<!-- -->
																				<p>&nbsp;</p>
																				<hr>

																					<div style="color:#000; font-size: 14px;">
																						<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">TOP-UP CREDIT:</h3>
																						<p>You can top-up at <a href="@COMPANY_CART_LINK@/?utm_campaign=attiv-res&utm_source=comser-893&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> where you can also manage warning limits to let you know when your credit is about to run out. <br>
																								<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Click here</a> for more details.</p>
																						</div>
																						<!-- -->
																						<hr>

																							<div style="color:#000; font-size: 14px;">
																								<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Cloud Customer Care at your service</h3>
																								<p>By signing in with your Aruba username and password, you can open a ticket at any time and send your technical questions straight to our support team.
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
	set @TemplateTitle_FR = N'Confirmation de l''activation du partenariat'
	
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

																	<p>Cher/chère @BUSINESSNAME@,<br>
																							 Nous confirmons votre inscription en tant que partenaire avec le nom d''utilisateur @LOGIN@. Veuillez trouver ci-dessous un résumé des informations nécessaires pour accéder au panneau des partenaires et gérer votre crédit.</p> 
																		<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">ACCÈS AU PANNEAU DES PARTENAIRES:</h3>
																		<p>
																			<span style="padding: 2px;">Adresse: <strong>http://admin.partner.cloud.it</strong>
																			</span>
																			<br>
																				<span style="padding: 2px;">Nom d''utilisateur: <strong>@USERNAME@</strong>
																				</span>
																				<br>
																					<span style="padding: 2px;">Mot de passe: <strong>@CLOUDPASSWORD@</strong>
																					</span>
																				</p>
																				<!-- -->
																				<p>&nbsp;</p>
																				<hr>

																					<div style="color:#000; font-size: 14px;">
																						<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">RECHARGER VOTRE CRÉDIT:</h3>
																						<p>Vous pouvez recharger votre crédit sur <a href="@COMPANY_CART_LINK@/?utm_campaign=attiv-res&utm_source=comser-893&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a>, vous pouvez aussi gérer votre limite de crédit au même endroit pour recevoir un message lorsque votre crédit arrive à épuisement. <br>
																								<a href="http://kb.cloud.it/computing/la-gestione-del-credito/avviso-soglia-minima-di-credito-disponibile.aspx?lang=@USER_LANG@" style="color: #035791;">Cliquez ici</a> pour plus d''informations.</p>
																						</div>
																						<!-- -->
																						<hr>

																							<div style="color:#000; font-size: 14px;">
																								<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service clientèle du Cloud à votre service</h3>
																								<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pouvez ouvrir un ticket chaque fois que vous le voulez et envoyer vos questions techniques directement à notre équipe du service d''aide.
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
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = @TemplateTitle_EN
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = @TemplateContent_EN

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

GO	
COMMIT
GO
