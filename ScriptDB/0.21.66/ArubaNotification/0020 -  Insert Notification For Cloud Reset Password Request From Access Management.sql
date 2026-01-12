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
	----------Reset Pwd Login created-------------
	----------------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 97

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Reset Password Request From Access Management'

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
	
	--LOGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--LINKRESETPASSWORD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LINKRESETPASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LINKRESETPASSWORD', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_SIGNATURE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_SIGNATURE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_SIGNATURE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = 'Aruba Cloud – Reimposta la tua Password'
	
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
							<!-- Newsletter -->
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
																											&egrave; stato richiesto il reset della Password relativa al suo Account <strong>@USERNAME@</strong>
																		</p>
																		<p>
																													Clicca sul link seguente per reimpostare la Password:
																		</p>
																		<p style="text-align: center">
																			<a href="@LINKRESETPASSWORD@" style="color: #035791;">Reimposta la password</a>
																		</p>
																		<p>Il link &egrave; attivo per 24 ore e pu&ograve; essere utilizzato un’unica volta.</p>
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
	set @TemplateTitle_ES = N'Aruba Cloud – Restablece tu Contraseña'
	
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
							<!-- Newsletter -->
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

																	<p>Estimado Cliente, <br>
																											Ha sido solicitado de restablecer la contraseña de su Cuenta<strong>@USERNAME@</strong>
																		</p>
																		<p>
																													Haga clic en el siguiente enlace para restablecer la contraseña:
																		</p>
																		<p style="text-align: center">
																			<a href="@LINKRESETPASSWORD@" style="color: #035791;">Restablecer contraseña</a>
																		</p>
																		<p>El enlace permanecerá activo por 24 horas y podrá ser utilizado por única vez.</p>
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
	set @TemplateTitle_EN = N'Aruba Cloud – Reset your Password'
	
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
							<!-- Newsletter -->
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
																											we have received a request to reset the Password for your Account <strong>@USERNAME@</strong>
																		</p>
																		<p>
																													Please click on the following link to reset your Password:
																		</p>
																		<p style="text-align: center">
																			<a href="@LINKRESETPASSWORD@" style="color: #035791;">Reset your password</a>
																		</p>
																		<p>The link will remain active for 24 hours and can only be used once.</p>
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
	set @TemplateTitle_FR = N'Aruba Cloud - Réinitialiser le mot de passe'
	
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
							<!-- Newsletter -->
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
																											Nous avons reçu une demande de réinitialisation du mot de passe pour votre compte <strong>@USERNAME@</strong>
																		</p>
																		<p>
																													Veuillez cliquer sur le lien suivant pour réinitialiser votre mot de passe:
																		</p>
																		<p style="text-align: center">
																			<a href="@LINKRESETPASSWORD@" style="color: #035791;">Réinitialiser votre mot de passe</a>
																		</p>
																		<p>Le lien sera actif pendant 24 heures et ne peut être utilisé qu''une seule fois.</p>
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
