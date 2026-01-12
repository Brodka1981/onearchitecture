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
	SET @notificationTypeId = 90

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Send Friend Voucher TellAFriend'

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
	
	--VOUCHERCODE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END


	--VOUCHERVALUE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'VOUCHERVALUE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'VOUCHERVALUE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--COMPANY_CART_LINK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'COMPANY_CART_LINK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'COMPANY_CART_LINK', @insertedParameterTypeID_string, 0, GETDATE(), @modifiedBy, null, null)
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
	set @TemplateTitle_IT = N'Voucher Aruba Cloud - Un amico ti ha appena inviato un codice per la prova gratuita'
	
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
																							 grazie ad uno dei tuoi amici, hai l’opportunità di provare i nostri servizi Cloud con un credito speciale in omaggio di € @VOUCHERVALUE@.</p><p>
																										Ecco il tuo <span style="padding: 2px;">CODICE VOUCHER: <strong>@VOUCHERCODE@ </strong>
																			</span>
																		</p>
																		<!-- -->
																		<p>&nbsp;</p>

																		<hr>
																			<div style="color:#000; font-size: 14px;">
																				<p>Usufruire del voucher è semplice: vai all''indirizzo <a href="@COMPANY_CART_LINK@?RechargeViewType=voucher&utm_campaign=taf&utm_source=comser-1042&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> ed inserisci il codice all''interno del box presente sulla pagina. Se sei già cliente Aruba utilizza la Login @aruba.it e la relativa Password, altrimenti registrati cliccando sul pulsante "Iscriviti" e riceverai un’e-mail di conferma. </p>
																				<p>L’ importo erogato gratuitamente potrà essere utilizzato fino all’esaurimento del credito ed integrato da ulteriori ricariche ordinate sul sito <a href="http://www.cloud.it" style="color: #035791;">http://www.cloud.it</a>. Non potrà essere utilizzato per ricaricare un account già esistente.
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
	set @TemplateTitle_ES = N'Cupón Aruba Cloud - Un amigo te ha apenas enviado un código para una prueba gratuita'
	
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
																							 Gracias a uno de tus amigos, tienes la oportunidad de probar nuestros servicios Cloud con un crédito especial de regalo de @VOUCHERVALUE@ €.</p><p>
																										Aquí tienes tu <span style="padding: 2px;">CÓDIGO DEL CUPÓN: <strong>@VOUCHERCODE@ </strong>
																			</span>
																		</p>
																		<!-- -->
																		<p>&nbsp;</p>

																		<hr>
																			<div style="color:#000; font-size: 14px;">
																				<p>Disfrutar del cupón es fácil: vete a la dirección <a href="@COMPANY_CART_LINK@?RechargeViewType=voucher&utm_campaign=taf&utm_source=comser-1042&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> e introduce el código dentro de la casilla que se encuentra en la página. Si ya eres cliente de Aruba utiliza el Login @aruba.it y la Contraseña correspondiente, sino regístrate haciendo clic en el botón “Inscríbete”
	y recibirás un correo electrónico de confirmación. </p>
																				<p>El importe suministrado gratuitamente se podrá utilizar hasta que se agote el crédito y complementar con posteriores recargas solicitadas en la página <a href="http://www.arubacloud.es" style="color: #035791;">http://www.arubacloud.es</a>. No se podrá utilizar para recargar una cuenta ya existente.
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
	set @TemplateTitle_EN = N'Aruba Cloud Voucher - A friend has sent you a code for a free trial'
	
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
																							 thanks to one of your friends, you have the opportunity to try our Cloud services with a special credit voucher worth € @VOUCHERVALUE@.</p><p>
																										Here is your <span style="padding: 2px;">VOUCHER CODE: <strong>@VOUCHERCODE@ </strong>
																			</span>
																		</p>
																		<!-- -->
																		<p>&nbsp;</p>

																		<hr>
																			<div style="color:#000; font-size: 14px;">
																				<p>It''s easy to redeem your voucher: go to <a href="@COMPANY_CART_LINK@?RechargeViewType=voucher&utm_campaign=taf&utm_source=comser-1042&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@</a> and enter the code in the relevant box. If you are already registered with Aruba, use your @aruba.it username and password. If not, register by clicking on “Register” and you will receive a confirmation email. </p>
																			<p>The total amount given away free of charge can be used until the credit runs out and added to subsequent top-ups made on the website <a href="http://www.arubacloud.com" style="color: #035791;">http://www.arubacloud.com</a>. It cannot be used to top-up an existing account.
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
	set @TemplateTitle_FR = N'Coupon Aruba Cloud - Un ami vous a envoyé un code à utiliser pour un essai gratuit'
	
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
																							 Grâce à l''un de vos amis, vous avez l''opportunité d''essayer nos services Cloud avec un coupon spécial d''une valeur de @VOUCHERVALUE@ €.</p><p>
																										Voici le <span style="padding: 2px;">CODE DE VOTRE COUPON : <strong>@VOUCHERCODE@ </strong>
																			</span>
																		</p>
																		<!-- -->
																		<p>&nbsp;</p>

																		<hr>
																			<div style="color:#000; font-size: 14px;">
																				<p>Pour utiliser votre coupon, rendez-vous simplement sur <a href="@COMPANY_CART_LINK@?RechargeViewType=voucher&utm_campaign=taf&utm_source=comser-1042&utm_medium=dem_comser&pk_campaign=dem_comser" style="color: #035791;">@COMPANY_CART_LINK@?RechargeViewType=voucher</a> et entrez le code dans la case prévue à cet effet. Si vous avez déjà un compte Aruba, utilisez votre nom d''utilisateur @aruba.it et votre mot de passe. Sinon, inscrivez-vous en cliquant sur "S''inscrire" et vous recevrez un e-mail de confirmation. </p>
																				<p>Le montant total attribué gratuitement peut être utilisé jusqu''à épuisement du solde et peut être ajouté aux recharges suivantes effectuées sur le site <a href="http://www.arubacloud.fr" style="color: #035791;">http://www.arubacloud.fr</a>. Il ne peut pas être utilisé avec un compte existant.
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

	----------------------------------------------------
	----------------- SMS IT ---------------------
	----------------------------------------------------
	
	declare @SmsTemplateTitle_IT nvarchar(max)
	set @SmsTemplateTitle_IT = N'Friend Tell-a-friend Cloud voucher sms'

	declare @SmsTemplateContent_IT nvarchar(max)
	set @SmsTemplateContent_IT = N'Grazie a un tuo amico, puoi provare i servizi Cloud di Aruba con un credito in omaggio di Euro @VOUCHERVALUE@  CODICE: @VOUCHERCODE@ attivalo su: www.cloud.it/voucher'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_IT,@SmsTemplateContent_IT)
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
	----------------- SMS DEFAULT ---------------------
	----------------------------------------------------
	
	declare @SmsTemplateTitle_DEFAULT nvarchar(max)
	set @SmsTemplateTitle_DEFAULT = N'Friend Tell-a-friend Cloud voucher sms'

	declare @SmsTemplateContent_DEFAULT nvarchar(max)
	set @SmsTemplateContent_DEFAULT = N'Thanks to your friend, you can test drive Aruba Cloud services using a free credit of Euro @VOUCHERVALUE@  CODE: @VOUCHERCODE@ activate it on: www.arubacloud.com/voucher'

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
	----------------- SMS EN ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_EN nvarchar(max)
	set @SmsTemplateTitle_EN = @SmsTemplateTitle_DEFAULT

	declare @SmsTemplateContent_EN nvarchar(max)
	set @SmsTemplateContent_EN = @SmsTemplateContent_DEFAULT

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
	set @SmsTemplateTitle_FR = N'Friend Tell-a-friend Cloud voucher sms'

	declare @SmsTemplateContent_FR nvarchar(max)
	set @SmsTemplateContent_FR = N'Grâce à votre ami, essayez les services Aruba Cloud en utilisant un crédit gratuit de @VOUCHERVALUE@ euros, CODE: @VOUCHERCODE@ à activer sur: www.arubacloud.fr/voucher'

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
	set @SmsTemplateTitle_ES = N'Friend Tell-a-friend Cloud voucher sms'

	declare @SmsTemplateContent_ES nvarchar(max)
	set @SmsTemplateContent_ES = N'Gracias a tus amigos, puedes probar nuestro servicio Cloud con un crédito de regalo de Euro @VOUCHERVALUE@ CODIGO: @VOUCHERCODE@ actívalo en: www.arubacloud.es/voucher'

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
