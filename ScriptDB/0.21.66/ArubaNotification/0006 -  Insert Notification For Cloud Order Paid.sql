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
	SET @notificationTypeId = 82

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Confirm Order Paid'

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

	--DISCOUNTCODE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DISCOUNTCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DISCOUNTCODE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--DISCOUNTPERCENTAGE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DISCOUNTPERCENTAGE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DISCOUNTPERCENTAGE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--VOUCHER_IT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHER_IT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHER_IT', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_ID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_ID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_ID', @insertedParameterTypeID_section, 0, GETDATE(), @modifiedBy, null, null)
	END

	--VOUCHERENDDATE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERENDDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERENDDATE', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
	END

	--ORDERID
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = N'Conferma Pagamento Ordine N° @ORDERID@ Aruba Cloud'
	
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

																	<p>Gentile Cliente, <br>
																												il pagamento relativo all''ordine in oggetto è andato a buon fine.<br> 
		In caso di prima attivazione, i dati di accesso del servizio saranno inviati quanto prima tramite e-mail.
																			</p>                                                                  
																			<!-- -->
																			<p>&nbsp;</p>
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<!--Link fatturazione-->
																					{COMPANY_ID=1}
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Fatture e Sistema di fatturazione</h3>
																					<p>Tutte le informazioni sono disponibili al seguente indirizzo: <a href="http://guide.hosting.aruba.it/pagamenti-e-fatturazione/fatturazione.aspx" style="color: #035791;">http://guide.hosting.aruba.it/pagamenti-e-fatturazione/fatturazione.aspx</a>
																					</p>
																					{/COMPANY_ID}
																					{VOUCHER_IT=True}
																					<p>
																						<span style="padding: 2px;"/>
																						<br> 
																							<span style="padding: 2px;">
																								<strong>SUBITO UN BUONO SCONTO DEL @DISCOUNTPERCENTAGE@%!</strong>
																							</span>
																							<br> 
		L''ordine in oggetto dà diritto a uno sconto del <strong>@DISCOUNTPERCENTAGE@%</strong> valido fino al @VOUCHERENDDATE@ per fare <strong>acquisti sul sito <a href="http://hosting.aruba.it?lang=@USER_LANG@" style="color: #035791;">http://hosting.aruba.it</a>
																								</strong> utilizzando il <strong>Codice Sconto</strong>
																								<strong>@DISCOUNTCODE@</strong>.<br> 
		È possibile consultare termini e condizioni di utilizzo del Buono Sconto cliccando <a href="https://hosting.aruba.it/termini-condizioni.aspx" style="color: #035791;">qui.</a>
																									<br> 
																									</p>
																					{/VOUCHER_IT}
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
																								<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;">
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
	set @TemplateTitle_ES = N'Confirmación de Pago Solicitud N° @ORDERID@ Aruba Cloud'
	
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
																											El pago correspondiente a la solicitud en cuestión se ha realizado correctamente.<br> 
	En caso de primera activación, los datos de acceso del servicio se enviarán lo antes posible a través de correo electrónico.
																			</p>                                                                  
																			<!-- -->
																			<p>&nbsp;</p>
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<!--Link fatturazione-->
															{COMPANY_ID=1}
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">   </h3>
																					<p>   </p>
															{/COMPANY_ID}
															{VOUCHER_IT=True}
																					<p>
																						<span style="padding: 2px;"/>
																						<br> 
																							<span style="padding: 2px;">
																								<strong>¡AHORA UN CUPÓN DE DESCUENTO DEL @DISCOUNTPERCENTAGE@%!</strong>
																							</span>
																							<br> 
	La solicitud en cuestión da derecho a un descuento del <strong>@DISCOUNTPERCENTAGE@%</strong> válido hasta el @VOUCHERENDDATE@ para hacer <strong>compras en la página <a href="http://hosting.aruba.it?lang=@USER_LANG@" style="color: #035791;">http://hosting.aruba.it</a>
																								</strong> utilizando el <strong>Código Descuento</strong>
																								<strong>@DISCOUNTCODE@</strong>.<br> 
	Se pueden consultar los términos y condiciones de uso del Cupón de Descuento haciendo clic <a href="https://hosting.aruba.it/termini-condizioni.aspx" style="color: #035791;">aquí.</a>
																									<br> 
																									</p>
															{/VOUCHER_IT}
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
																								<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;">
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
	set @TemplateTitle_EN = N'Payment Confirmation for Order No. @ORDERID@ Aruba Cloud'
	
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

																	<p>Dear Customer, <br>
																											your payment for this order was successful.<br> 
	For first-time activation, your login details will be sent as soon as possible by email.
																			</p>                                                                  
																			<!-- -->
																			<p>&nbsp;</p>
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<!--Link fatturazione-->
															{COMPANY_ID=1}
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">   </h3>
																					<p>   </p>
															{/COMPANY_ID}
															{VOUCHER_IT=True}
																					<p>
																						<span style="padding: 2px;"/>
																						<br>
																							<span style="padding: 2px;">
																								<strong>IMMEDIATE DISCOUNT OF @DISCOUNTPERCENTAGE@%!</strong>
																							</span>
																							<br> 
	This order entitles you to a discount of <strong>@DISCOUNTPERCENTAGE@%</strong> valid until @VOUCHERENDDATE@ to <strong>spend on the website <a href="http://hosting.aruba.it?lang=@USER_LANG@" style="color: #035791;">http://hosting.aruba.it</a>
																								</strong> using the <strong>Discount Code</strong>
																								<strong>@DISCOUNTCODE@</strong>.<br> 
	See terms and conditions for the Discount Voucher by clicking <a href="https://hosting.aruba.it/termini-condizioni.aspx" style="color: #035791;">here.</a>
																									<br> 
	{/VOUCHER_IT}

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
																								<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;">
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
	set @TemplateTitle_FR = N'Confirmation du paiement pour la commande Aruba Cloud n° @ORDERID@'
	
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

																	<p>Cher client, <br>
																											Votre paiement a été effectué.<br> 
	Pour une première activation, vous recevrez vos informations de connexion par e-mail dans les meilleurs délais.
																			</p>                                                                  
																			<!-- -->
																			<p>&nbsp;</p>
																			<hr>

																				<div style="color:#000; font-size: 14px;">
																					<!--Link fatturazione-->
															{COMPANY_ID=1}
																					<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">   </h3>
																					<p>   </p>
															{/COMPANY_ID}
															{VOUCHER_IT=True}
																					<p>
																						<span style="padding: 2px;"/>
																						<br> 
																							<span style="padding: 2px;">
																								<strong>RÉDUCTION IMMÉDIATE DE @DISCOUNTPERCENTAGE@%!</strong>
																							</span>
																							<br> 
	Cette commande vous donne droit à une réduction de <strong>@DISCOUNTPERCENTAGE@%</strong> valide jusqu''au @VOUCHERENDDATE@ à <strong>dépenser sur le site internet <a href="http://hosting.aruba.it?lang=@USER_LANG@" style="color: #035791;">http://hosting.aruba.it</a>
																								</strong> en utilisant le <strong>code de promotion</strong>
																								<strong>@DISCOUNTCODE@</strong>.<br> 
	Consultez les conditions d''utilisation du coupon de réduction en cliquant <a href="https://hosting.aruba.it/termini-condizioni.aspx" style="color: #035791;">ici.</a>
																									<br> 
																									</p>
															{/VOUCHER_IT}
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
																								<img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;">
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
