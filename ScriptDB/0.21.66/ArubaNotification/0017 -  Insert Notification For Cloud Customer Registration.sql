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
	SET @notificationTypeId = 98

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Customer Registration'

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
	
	--BRAND_NAME
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'BRAND_NAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'BRAND_NAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--LOGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--IDORDINE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--PASSWORD
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORD')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORD', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = N'Benvenuto, ti confermiamo l''iscrizione su @BRAND_NAME@'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = N'<!DOCTYPE html>
	<html>
			<head>
					<meta http-equiv="content-type" content="text/html; charset=UTF-8">
					<meta charset="utf-8">
					<title>CLOUD ARUBA</title>
			</head>
			<body style="padding: 0px; margin: 0px;">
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

																										 <p>Grazie per esserti iscritto su <span style="padding: 0px;">@BRAND_NAME@</span>!<br></p>
                                                    
																											<p>Di seguito i tuoi codici di accesso personali:<br>
																													<span style="padding: 2px;">Login: <strong>@LOGIN@</strong></span><br>
																													<span style="padding: 2px;">Password: <strong>@PASSWORD@</strong></span>
																											</p>
																											<p>Potrai utilizzare questi parametri per accedere alla tua Area Clienti e controllare lo stato dei tuoi ordini e i servizi attivi.</p>
																											<p>Ti ricordiamo inoltre che potrai utilizzare gli stessi dati per l’acquisto, la gestione o il rinnovo di ulteriori servizi Aruba.</p>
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
																									<td style="padding:15.0px 0; text-align:center; font-size:12px;">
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
	</body></html>
	'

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
	set @TemplateTitle_ES = N'Bienvenido, te confirmamos la inscripción en @BRAND_NAME@'
	
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = N'<!DOCTYPE html>
	<html>
			<head>
					<meta http-equiv="content-type" content="text/html; charset=UTF-8">
					<meta charset="utf-8">
					<title>CLOUD ARUBA</title>
			</head>
			<body style="padding: 0px; margin: 0px;">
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

																										 <p>Gracias por haberte inscripto en <span style="padding: 0px;">@BRAND_NAME@</span>!<br></p>
                                                    
																											<p>Seguidamente tus códigos de acceso personales:<br>
																													<span style="padding: 2px;">Login: <strong>@LOGIN@</strong></span><br>
																													<span style="padding: 2px;">Contraseña: <strong>@PASSWORD@</strong></span>
																											</p>
																											<p>Podrás utilizar estos parámetros para acceder a tu Área Clientes y controlar el estado de tus pedidos y los servicios activos.</p>
																											<p>Te recordamos además que podrás utilizar los mismos datos para la compra, gestión o renovación de nuevos servicios Aruba.</p>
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
																									<td style="padding:15.0px 0; text-align:center; font-size:12px;">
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
	set @TemplateTitle_EN = 'Welcome, we confirm your registration with @BRAND_NAME@'
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '<!DOCTYPE html>
	<html>
			<head>
					<meta http-equiv="content-type" content="text/html; charset=UTF-8">
					<meta charset="utf-8">
					<title>CLOUD ARUBA</title>
			</head>
			<body style="padding: 0px; margin: 0px;">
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

																										 <p>Thank you for registering on <span style="padding: 0px;">@BRAND_NAME@</span>!<br></p>
                                                    
																											<p>Your personal login details are as follows:<br>
																													<span style="padding: 2px;">Login: <strong>@LOGIN@</strong></span><br>
																													<span style="padding: 2px;">Password: <strong>@PASSWORD@</strong></span>
																											</p>
																											<p>You can use these details to access your Customer Area and to check the status of your orders and active services.</p>
																											<p>We remind you that you can also use the same details to purchase, manage or renew other Aruba services.</p>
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
																									<td style="padding:15.0px 0; text-align:center; font-size:12px;">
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
	set @TemplateTitle_FR = N'Benvenuto, ti confermiamo l''iscrizione su @BRAND_NAME@ - FR'
	
	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = 'Template Registrazioni - BRAND NAME: @BRAND_NAME@ - LOGIN: @LOGIN@ - PASSWORD: @PASSWORD@
	@COMPANY_SIGNATURE@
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
