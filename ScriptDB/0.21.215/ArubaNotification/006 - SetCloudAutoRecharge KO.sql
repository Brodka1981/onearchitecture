USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	DECLARE @serviceTypeID int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	DECLARE @languageID_EN int
	SET @languageID_EN = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'en')
	DECLARE @languageID_FR int
	SET @languageID_FR = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'fr')
	DECLARE @languageID_ES int
	SET @languageID_ES = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'es')
	DECLARE @languageID_DEF int
	SET @languageID_DEF = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')

	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	-----------------------------------------------------------------------		
	---------- Cloud coupon try-and-buy existing order        -------------
	-----------------------------------------------------------------------		
	DECLARE @notificationTypeId int = 130
	DECLARE @notificationTypeDescription varchar(200) = N'SetCloudAutoRecharge KO'
	DECLARE @USERNAME_parameter varchar(200) = N'USERNAME'
	DECLARE @CUSTOMER_AREA_LINK varchar(200) = N'CUSTOMER_AREA_LINK'
	DECLARE @COMPANY_SIGNATURE_parameter varchar(200) = N'COMPANY_SIGNATURE'
	DECLARE @COMPANY_MAIN_WEBSITE_parameter varchar(200) = N'COMPANY_MAIN_WEBSITE'	


	DECLARE @TemplateTitle_IT nvarchar(max) = 'AVVISO IMPORTANTE: l''attivazione della ricarica automatica non &egrave; andata a buon fine'
	DECLARE @TemplateTitle_FR nvarchar(max) = 'AVIS IMPORTANT : l''activation de la recharge automatique n''a pas abouti'
	DECLARE @TemplateTitle_ES nvarchar(max) = 'AVISO IMPORTANTE: no ha sido posible realizar la activación de la recarga automática'
	DECLARE @TemplateTitle_EN nvarchar(max) = 'IMPORTANT MESSAGE: auto top-up has not been activated successfully'
	DECLARE @TemplateTitle_DEF nvarchar(max) = 'IMPORTANT MESSAGE: auto top-up has not been activated successfully';

	
	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @notificationTypeDescription)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationTypeDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	

	--Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @USERNAME_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @USERNAME_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @CUSTOMER_AREA_LINK)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @CUSTOMER_AREA_LINK, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_SIGNATURE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_SIGNATURE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	--COMPANY_MAIN_WEBSITE
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_MAIN_WEBSITE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_MAIN_WEBSITE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	----- ITALIANO ----------------------------------------------------------------------------------------------------------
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
																	<p>
																		Gentile cliente,<br/>
																		ti informiamo che non &egrave; stato possibile impostare la ricarica automatica per l''account @USERNAME@ a causa di problemi tecnici.<br/><br/>
																		Ti invitiamo a contattare il nostro servizio di assistenza che potr&agrave; aiutarti a risolvere il problema e ad impostare correttamente il servizio di autoricarica.<br/>
																		<p style="text-align: center;"><a href="@CUSTOMER_AREA_LINK@" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">APRI UN TICKET</a></p>
																		<div style="color:#000; font-size: 14px;">
																		<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Il tuo credito sta terminando?</h3>																		
																		<p>In attesa di ricevere aiuto per l''impostazione della ricarica automatica dal nostro servizio di assistenza, se il tuo credito &egrave; in esaurimento, effettua una ricarica manualmente. In questo modo tutti i tuoi servizi resteranno attivi.</p>
																		</div>
																		<h2 style="color:#0497D6;">Il Customer Care Cloud al tuo servizio</h2>																				
																		Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste tecniche direttamente al reparto di competenza.
																		<br/><br/>
																		@COMPANY_SIGNATURE@																																			
																	</p>
																</td>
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
																					<span>Copyright ɲ016 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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

	-- Template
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
	
	----- INGLESE ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = '<!DOCTYPE html>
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

																						it has not been possible to set up the auto top-up for the account @USERNAME@ due to technical issues. </p>
																							<!-- -->
																							<p>Please contact our customer support team who will help you solve this issue and set up the auto top-up service.</p>
																							<p style="text-align: center;"><a href="@CUSTOMER_AREA_LINK@" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">Open a Support Ticket</a></p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Is your credit about to expire?</h3>
																							<p>While you wait to get help setting up the auto top-ups from our customer support team, if your credit is about to run out, you can top up manually. This means that your services will continue to be active.</p>
																							</div>
																							<!-- -->
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Cloud Customer Care at your service</h3>
																									<p>By signing in with your Aruba username and password, you can contact support at any time and send your technical questions.</p>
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
                                                    <span>Copyright ©2017 Aruba S.p.A.- VAT no. 01573850516 - All rights reserved - </span>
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

	-- Template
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
	
	----- FRANCESE ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = '<!DOCTYPE html>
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

																							<p>Cher client,<br>
																						 nous vous informons qu''&agrave; cause d''un probl&egrave;me technique, il n''a pas &eacute;t&eacute; possible de d&eacute;finir la recharge automatique pour le compte @USERNAME@. </p>
																							<!-- -->
																							<p>Nous vous invitons &agrave; contacter notre service d''assistance qui pourra vous aider &agrave; r&eacute;soudre le probl&egrave;me et &agrave; d&eacute;finir correctement le service de recharge automatique.</p>
																							<p style="text-align: center;"><a href="@CUSTOMER_AREA_LINK@" class="button-orange" style="background: #f86313; moz-border-radius:3px; -webkit-border-radius: 3px;border-radius: 3px; background-clip: padding-box; text-shadow: 0px -1px 1px rgba(0,0,0,0.3); color: #ffffff; text-decoration: none;  display: inline-block; padding: 7px 15px 9px; border: 0px;">Ouvrir un Ticket</a></p>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Votre cr&eacute;dit est presque &eacute;puis&eacute; ?</h3>
																							<p>En attendant de recevoir l''aide de notre service d''assistance pour d&eacute;finir la recharge automatique, si votre cr&eacute;dit est presque &eacute;puis&eacute;, effectuez une recharge manuellement. Ainsi tous vos services resteront actifs.</p>
																							</div>
																							<!-- -->
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Service client Cloud &agrave; votre service</h3>
																									<p>En vous connectant avec votre nom d''utilisateur et votre mot de passe Aruba, vous pourrez &agrave; tout moment ouvrir un ticket et envoyer vos questions techniques directement &agrave; notre &eacute;quipe sp&eacute;cialis&eacute;e.</p>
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
                                                    <span>Copyright ©2017 Aruba S.p.A.- P.I. 01573850516 - Tous droits r&eacute;serv&eacute;s - </span>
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

	-- Template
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
	
	
	
----- SPAGNOLO ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = '<!DOCTYPE html>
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
																							te informamos que el servicio de recarga automática para la cuenta @USERNAME@ ha sido activado correctamente. </p>
																							<!-- -->
																							<p>A partir de este momento no tendrás que preocuparte de realizar la recarga de tu cr&eacute;dito Cloud.</p>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>En el caso que el pago automático a trav&eacute;s del servicio de recarga automática no tuviera &eacute;xito (porque, a modo de ejemplo, tu tarjeta de cr&eacute;dito hubiera vencido o tu cr&eacute;dito PayPal fuese insuficiente), recibirás una notificación. En dicho caso, deberás proceder a recargar tu cr&eacute;dito manualmente para evitar que, cuando &eacute;ste se agote, tus servicios Cloud sean desactivados hasta que realices una nueva recarga.</p>
																							</div>
																							<hr>
																							<div style="color:#000; font-size: 14px;">
																									<p>En cualquier momento, a trav&eacute;s de tu Área Clientes personal, puedes verificar y modificar la configuración del servicio de recarga automática. Puedes tambi&eacute;n desactivar la recarga automática en cualquier momento.</p>
																							</div>
																							<!-- -->
																							<hr>
									
																							<div style="color:#000; font-size: 14px;">
																							<h3 style="color: #0397d6; border-bottom: 1px solid #eee;">El Customer Care Cloud a tu servicio</h3>
																									<p>Iniciando sesión con el login y la contraseña de Aruba, en cualquier momento podrás abrir un ticket y enviar tus solicitudes t&eacute;cnicas directamente al departamento de competencia.</p>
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

	-- Template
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
	
	
		----- INGLESE ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_DEF nvarchar(max)
	set @TemplateContent_DEF = @TemplateContent_EN

	-- Template
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_DEF AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_DEF, @mailDeliveryChannelID,'Html',@TemplateTitle_DEF,@TemplateContent_DEF )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent_DEF,
		       TemplateTitle = @TemplateTitle_DEF,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_DEF 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END	

GO	
COMMIT
GO
