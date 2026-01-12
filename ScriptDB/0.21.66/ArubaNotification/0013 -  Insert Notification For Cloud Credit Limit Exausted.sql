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
	SET @notificationTypeId = 88

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Credit Limit Exausted'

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

	--USERNAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_SIGNATURE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_SIGNATURE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_SIGNATURE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_CART_LINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_CART_LINK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_CART_LINK', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = N'AVVISO IMPORTANTE Il tuo credito Aruba Cloud è esaurito.'
	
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

																	<p>Gentile Cliente,<br>
																							 il credito associato all’account @USERNAME@ è esaurito e i servizi associati a tale account sono stati disattivati.</p> 
																		<p>Ricarica subito il credito e potrai riattivare i tuoi servizi! Puoi farlo direttamente online scegliendo la modalità di pagamento che preferisci. </p>
																		<p style="text-align: center;">
																			<table border="0" width="100%" cellspacing="0" cellpadding="0">
																				<tbody>
																					<tr>
																						<td>
																							<table border="0" cellspacing="0" cellpadding="0" align="center">
																								<tbody>
																									<tr>
																										<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																											<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" target="_blank">RICARICA SUBITO</a>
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
																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Riattivazione dei servizi e monitoraggio degli ordini </h3>
																				<p>Appena il credito Cloud sarà ricaricato, potrai riattivare i tuoi servizi accedendo al Pannello di Gestione Cloud con il tuo account ARU e relativa password. </p>
																			</div>
																			<!-- -->
																			<p>&nbsp;</p>

																			<hr>
																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Importante </h3>
																					<p>Ti ricordiamo che trascorsi sette giorni dalla fine del credito senza che sia stato effettuato alcun ordine di ricarica, i Cloud Server saranno automaticamente archiviati e tutte le risorse di rete disconnesse. <br>
	Dopo dieci giorni dall’archiviazione, se ancora non è stata effettuata alcuna ricarica, tutti i Cloud Server e le risorse acquistate verranno definitivamente cancellate.</p>

																					</div>
																					<!-- -->
																					<p>&nbsp;</p>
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
	set @TemplateTitle_ES = N'AVISO IMPORTANTE Tu crédito Aruba Cloud se ha agotado.'
	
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

																	<p>Estimado Cliente:<br>
																							 El crédito asociado a la cuenta @USERNAME@ se ha agotado y los servicios asociados a dicha cuenta han sido desactivados.</p> 
																		<p>¡Recarga ahora el crédito y podrás volver a activar tus servicios! Puedes hacerlo directamente online eligiendo la modalidad de pago que prefieras. </p>
																		<p style="text-align: center;">
																			<table border="0" width="100%" cellspacing="0" cellpadding="0">
																				<tbody>
																					<tr>
																						<td>
																							<table border="0" cellspacing="0" cellpadding="0" align="center">
																								<tbody>
																									<tr>
																										<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																											<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" target="_blank">RECARGAR AHORA</a>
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
																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Reactivación de los servicios y monitorización de las solicitudes </h3>
																				<p>Una vez que el crédito Cloud se haya recargado, podrás volver a activar tus servicios accediendo al Panel de Gestión Cloud con tu cuenta ARU y la contraseña correspondiente. </p>
																			</div>
																			<!-- -->
																			<p>&nbsp;</p>

																			<hr>
																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Importante </h3>
																					<p>Te recordamos que una vez transcurridos siete días desde que se ha agotado el crédito sin que se haya realizado ninguna solicitud de recarga, los Cloud Server se archivarán automáticamente y todos los recursos de red serán desconectados. <br>
	Tras 10 días desde el archivo, si todavía no se ha realizado ninguna recarga, todos los Cloud Server y los recursos adquiridos se cancelarán definitivamente.</p>

																					</div>
																					<!-- -->
																					<p>&nbsp;</p>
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
	set @TemplateTitle_EN = N'IMPORTANT WARNING Your Aruba Cloud credit has run out.'
	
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

																	<p>Dear Customer,<br>
																							 the credit for the @USERNAME@ account has run out and the services associated with this account have been disabled.</p> 
																		<p>Top-up your credit now and reactivate your services! You can top-up online using the payment option you prefer. </p>
																		<p style="text-align: center;">
																			<table border="0" width="100%" cellspacing="0" cellpadding="0">
																				<tbody>
																					<tr>
																						<td>
																							<table border="0" cellspacing="0" cellpadding="0" align="center">
																								<tbody>
																									<tr>
																										<td style="font-family: Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius: 3px; border-radius: 3px;" align="center" bgcolor="#f86313">
																											<a style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;" href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" target="_blank">TOP-UP NOW</a>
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
																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Reactivate your services and monitor orders </h3>
																				<p>Once your Cloud credit has been topped up, you will be able to reactivate your services by entering the Cloud Control Panel with your ARU username and password. </p>
																			</div>
																			<!-- -->
																			<p>&nbsp;</p>

																			<hr>
																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Important </h3>
																					<p>We remind you that if you have not topped up within seven days after your credit has run out, the Cloud Servers will automatically be archived and all the network resources will be disconnected. <br>
	If, ten days after archiving, your credit has still not been topped up, all the Cloud Servers and resources purchased will be permanently cancelled.</p>

																					</div>
																					<!-- -->
																					<p>&nbsp;</p>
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
	set @TemplateTitle_FR = N'AVIS IMPORTANT Votre crédit Aruba est épuisé.'
	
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

																	<p>Cher client,<br>
																							 Le crédit du compte @USERNAME@ est épuisé et les services associés au compte ont été désactivés.</p> 
																		<p>Faites une recharge de crédit dès maintenant pour réactiver vos services! Vous pouvez recharger votre compte en ligne en utilisant l''option de paiement de votre choix. </p>
																		<p style="text-align: center;">
																			<!-- -->
																			<table width="100%" border="0" cellspacing="0" cellpadding="0">
																				<tr>
																					<td>
																						<table border="0" cellspacing="0" cellpadding="0" align="center">
																							<tr>
																								<td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center">
																									<a href="@COMPANY_CART_LINK@/?utm_campaign=cred-es&utm_source=comser-899&utm_medium=dem_comser&pk_campaign=dem_comser" target="_blank" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">RECHARGER MAINTENANT</a>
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
																				<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Réactivez vos services pour voir vos commandes </h3>
																				<p>Une fois la recharge effectuée, vous pourrez réactiver vos services en accédant au tableau de configuration du Cloud avec votre nom d''utilisateur et votre mot de passe ARU. </p>
																			</div>
																			<!-- -->
																			<p>&nbsp;</p>

																			<hr>
																				<div style="color:#000; font-size: 14px;">
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Important </h3>
																					<p>Nous voulons vous rappeler que si vous n''avez pas effectué une recharge dans les sept jours après l''épuisement de votre crédit, les serveurs du Cloud seront automatiquement archivés, et toutes les ressources du réseau seront déconnectées. <br>
	Si vous n''avez pas toujours pas rechargé votre crédit dix jours après l''archivage, tous les serveurs du Cloud et les ressources achetées seront annulés de façon permanente.</p>

																					</div>
																					<!-- -->
																					<p>&nbsp;</p>
																					<hr>

																						<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service clientèle du Cloud à votre service</h3>
																							<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pouvez ouvrir un ticket chaque fois que vous le voulez et envoyer vos questions techniques directement à notre équipe du service d''aide.</p>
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

	----------------------------------------------------
	----------------- SMS DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateSMSTitle_DEFAULT nvarchar(max)
	set @TemplateSMSTitle_DEFAULT = 'Send SMS Credit Exausted'
	
	declare @TemplateSMSContent_DEFAULT nvarchar(max)
	set @TemplateSMSContent_DEFAULT = 'To reactivate your services please top-up your account. Aruba Cloud'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @smsDeliveryChannelID,'Html',@TemplateSMSTitle_DEFAULT,@TemplateSMSContent_DEFAULT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateSMSContent_DEFAULT,
		       TemplateTitle = @TemplateSMSTitle_DEFAULT,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_Default
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS IT ---------------------
	----------------------------------------------------

	declare @TemplateSMSTitle_IT nvarchar(max)
	set @TemplateSMSTitle_IT = 'Invio SMS Credito Esaurito'
	
	declare @TemplateSMSContent_IT nvarchar(max)
	set @TemplateSMSContent_IT = 'Per riattivare i servizi acquistati la invitiamo ad effettuare una ricarica. Aruba Cloud'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @smsDeliveryChannelID,'PlainText',@TemplateSMSTitle_IT,@TemplateSMSContent_IT )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateSMSContent_IT,
		       TemplateTitle = @TemplateSMSTitle_IT,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS EN ---------------------
	----------------------------------------------------

	declare @TemplateSMSTitle_EN nvarchar(max)
	set @TemplateSMSTitle_EN = 'Send SMS Credit Exausted'
	
	declare @TemplateSMSContent_EN nvarchar(max)
	set @TemplateSMSContent_EN = 'To reactivate your services please top-up your account. Aruba Cloud'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_EN AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_EN, @smsDeliveryChannelID,'PlainText',@TemplateSMSTitle_EN,@TemplateSMSContent_EN )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateSMSContent_EN,
		       TemplateTitle = @TemplateSMSTitle_EN,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_EN
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS FR ---------------------
	----------------------------------------------------

	declare @TemplateSMSTitle_FR nvarchar(max)
	set @TemplateSMSTitle_FR = 'Send SMS Credit Exausted'
	
	declare @TemplateSMSContent_FR nvarchar(max)
	set @TemplateSMSContent_FR = 'Veuillez approvisionner votre compte pour réactiver les services. Cloud Aruba'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_FR AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_FR, @smsDeliveryChannelID,'PlainText',@TemplateSMSTitle_FR,@TemplateSMSContent_FR )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateSMSContent_FR,
		       TemplateTitle = @TemplateSMSTitle_FR,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_FR
		   AND [ChannelID] =  @smsDeliveryChannelID
	END
	
	----------------------------------------------------
	----------------- SMS ES ---------------------
	----------------------------------------------------

	declare @TemplateSMSTitle_ES nvarchar(max)
	set @TemplateSMSTitle_ES = 'Send SMS Credit Exausted'
	
	declare @TemplateSMSContent_ES nvarchar(max)
	set @TemplateSMSContent_ES = 'Para reactivar los servicios adquiridos le invitamos a efectuar una recarga. Aruba Cloud'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_ES AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_ES, @smsDeliveryChannelID,'PlainText',@TemplateSMSTitle_ES,@TemplateSMSContent_ES )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateSMSContent_ES,
		       TemplateTitle = @TemplateSMSTitle_ES,
			   MailFormat = 'PlainText'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_ES
		   AND [ChannelID] =  @smsDeliveryChannelID
	END

GO	
COMMIT
GO
