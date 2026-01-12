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
	DECLARE @notificationTypeId int = 120
	DECLARE @notificationTypeDescription varchar(200) = N'Cloud coupon try-and-buy existing order'
	DECLARE @COMPANY_MAIN_WEBSITE_parameter varchar(200) = N'COMPANY_MAIN_WEBSITE'
	DECLARE @COMPANY_SIGNATURE_parameter varchar(200) = N'COMPANY_SIGNATURE'
	DECLARE @TemplateTitle_IT nvarchar(max) = 'Attivazione voucher fallita - Codice già utilizzato'
	DECLARE @TemplateTitle_FR nvarchar(max) = 'Activation du coupon impossible - Code déjà utilisé'
	DECLARE @TemplateTitle_ES nvarchar(max) = 'Activación cupón fallida - Código ya utilizado'
	DECLARE @TemplateTitle_EN nvarchar(max) = 'Activation of voucher failed - Code already used'
	DECLARE @TemplateTitle_DEF nvarchar(max) = 'Activation of voucher failed - Code already used';

	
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
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_MAIN_WEBSITE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_MAIN_WEBSITE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @COMPANY_SIGNATURE_parameter)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @COMPANY_SIGNATURE_parameter, @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	


	----- ITALIANO ----------------------------------------------------------------------------------------------------------
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
	<!DOCTYPE html>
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
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160" alt="Aruba Cloud">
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

                                                    <p>Gentile Cliente,<br>
                                                   la presente per informarLa che abbiamo preso in carico la Sua richiesta.</p>
                                                    <p>Le ricordiamo che il voucher viene erogato per provare i vantaggi e le funzionalità del servizio Cloud di Aruba e, poiché Lei ha già eseguito un ordine e sta già utilizzando il servizio, La invitiamo a contattare il Customer Care Cloud al numero 05750508.</p>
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
	set @TemplateContent_EN = '
<!DOCTYPE html>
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
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160" alt="Aruba Cloud">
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

                                                    <p>Dear Customer,<br>
                                                   we inform you that we have received your Cloud Voucher request.</p>
                                                    <p>Please note that the aim of our Cloud vouchers is to allow users to try out the features and
benefits of our Cloud service. As you have already placed an order and are using our Cloud
service, we kindly ask you to contact our Cloud Customer Care team on the
number +39 05750508.</p>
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
	set @TemplateContent_FR = '
<!DOCTYPE html>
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
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160" alt="Aruba Cloud">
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

                                                    <p>Cher client,<br>
                                                   nous vous informons que votre demande a bien été prise en compte.</p>
                                                    <p>Nous vous rappelons que le coupon sert à essayer les avantages et les fonctionnalités du service Cloud d''Aruba. Étant donné que vous avez déjà effectué une commande et que vous utilisez le service, nous vous invitons à contacter le Service client Cloud au 0810 710 300.</p>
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
                                                    <span>Copyright ©2016 Aruba S.p.A.- P.I. 01573850516 - Tous droits réservés - </span>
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
	set @TemplateContent_ES = '
<!DOCTYPE html>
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
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160" alt="Aruba Cloud">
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

                                                    <p>Estimado Cliente,<br>
                                                  le informamos que hemos recibido su solicitud.</p>
                                                    <p>Después de haber realizado las comprobaciones, nos consta que ya hemos enviado un cupón a su
número de móvil, por lo tanto si necesita probar las ventajas y las funciones del servicio Cloud de
Aruba, Le invitamos a que se ponga en contacto con el Customer Care Cloud en el
número +39 05750508.</p>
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
	set @TemplateContent_DEF = '
<!DOCTYPE html>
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
                                                        <img src="https://www.cloud.it/images/companylogo.aspx" width="160" alt="Aruba Cloud">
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

                                                    <p>Dear Customer,<br>
                                                   we inform you that we have received your Cloud Voucher request.</p>
                                                    <p>Please note that the aim of our Cloud vouchers is to allow users to try out the features and
benefits of our Cloud service. As you have already placed an order and are using our Cloud
service, we kindly ask you to contact our Cloud Customer Care team on the
number +39 05750508.</p>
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
