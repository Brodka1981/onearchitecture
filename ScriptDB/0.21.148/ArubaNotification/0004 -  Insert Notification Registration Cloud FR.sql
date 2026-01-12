USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	DECLARE @notificationTypeId int	
	DECLARE @defaultSender VARCHAR(255) 	
	DECLARE @LanguageCode VARCHAR(2) 	
	DECLARE @NotificationName NVARCHAR(250)
	DECLARE @TemplateTitle NVARCHAR(1000)
	declare @TemplateContent nvarchar(max)
	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @ParameterName NVARCHAR(50)
	DECLARE @ParameterTypeId int
	DECLARE @ParameterIsMandatory bit
	
	--Parameters
	SET @modifiedBy = N'system'
	SET @defaultSender = N'Aruba Cloud <comunicazioni@staff.aruba.it>'
	SET @notificationTypeId = 125	
	SET @NotificationName = 'Customer Created Cloud'
	SET @LanguageCode = 'fr'
	SET @TemplateTitle = 'Bienvenue, nous confirmons votre inscription avec le nom @BRAND_NAME@'
	SET @TemplateContent = '
<!DOCTYPE html>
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
                                                    <a href="http://www.cloud.it/" class="logo-link">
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

                                                   <p>Merci de votre inscription avec <span style="padding: 0px;">@BRAND_NAME@</span>!<br></p>
                                                    
                                                    <p>Voici vos informations de connexion personnelles:<br>
                                                        <span style="padding: 2px;">Nom d''utilisateur: <strong>@LOGIN@</strong></span><br>
                                                        <span style="padding: 2px;">Mot de passe: <strong>@PASSWORD@</strong></span>
                                                    </p>
                                                    <p>Vous pouvez utiliser ces informations pour accéder à votre espace client et voir le statut de vos commandes et vos services actifs.</p>
                                                    <p>Nous vous rappelons que vous pouvez aussi utiliser les mêmes informations pour acheter, gérer ou renouveler d''autres services Aruba.</p>
                                                    <!-- -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        {COMPANY_SIGNATURE_SECTION=Aruba}
															_____________________________________________<br/>
															Customer Care Aruba S.p.A.<br/>
															<br/>
															<a href="http://www.aruba.it">www.aruba.it </a><br/>
															<a href="http://assistenza.aruba.it">assistenza.aruba.it </a><br/>
															_____________________________________________ 

														{/COMPANY_SIGNATURE_SECTION}
														{COMPANY_SIGNATURE_SECTION=CloudIt}
															_____________________________________________<br/>
															Customer Care Aruba S.p.A.<br/>
															<br/>
															<a href="http://www.aruba.it">www.aruba.it </a><br/>
															<a href="http://assistenza.aruba.it">assistenza.aruba.it </a><br/>
															_____________________________________________ 

														{/COMPANY_SIGNATURE_SECTION}
														{COMPANY_SIGNATURE_SECTION=CloudFr}
															_____________________________________________<br/>
															Customer Care ArubaCloud.fr<br/>
															<br/>
															<a href="http://www.arubacloud.fr">www.arubacloud.fr</a><br/>
															<a href="http://assistance.aruba.it">assistance.aruba.it</a><br/>
															_____________________________________________

														{/COMPANY_SIGNATURE_SECTION}
														{COMPANY_SIGNATURE_SECTION=CloudEs}
															_____________________________________________<br/>
															Customer Care ArubaCloud.es<br/>
															<br/>
															<a href="http://www.arubacloud.es">www.arubacloud.es</a><br/>
															<a href="http://asistencia.aruba.it">asistencia.aruba.it</a><br/>
															_____________________________________________

														{/COMPANY_SIGNATURE_SECTION}
														{COMPANY_SIGNATURE_SECTION=CloudEn}
															_____________________________________________<br/>
															ArubaCloud.com Customer Care<br/>
															<br/>
															<a href="http://www.arubacloud.com">www.arubacloud.com</a><br/>
															<a href="http://support.aruba.it">support.aruba.it</a><br/>
															_____________________________________________ 

														{/COMPANY_SIGNATURE_SECTION}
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
                                                    <span>Copyright &copy;2017 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>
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


	DECLARE @languageID int
	SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)
		
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')	
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')	

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @NotificationName)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[DefaultSender])
		VALUES (@NotificationName, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy, @defaultSender)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
		
		UPDATE [dbo].[Notification]
		SET [DefaultSender] = @defaultSender
		WHERE [NotificationID] = @insertedNotificationId
	END	
	
	-- Parameters
	--LOGIN
	SET @ParameterName = 'LOGIN'
	SET @ParameterTypeId = @insertedParameterTypeID_string
	SET @ParameterIsMandatory = 1
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
	END
	
	--PASSWORD
	SET @ParameterName = 'PASSWORD'
	SET @ParameterTypeId = @insertedParameterTypeID_string
	SET @ParameterIsMandatory = 1
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
	END	

	--BRAND_NAME
	SET @ParameterName = 'BRAND_NAME'
	SET @ParameterTypeId = @insertedParameterTypeID_string
	SET @ParameterIsMandatory = 1
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
	END	
	
	--COMPANY_SIGNATURE_SECTION
	SET @ParameterName = 'COMPANY_SIGNATURE_SECTION'
	SET @ParameterTypeId = @insertedParameterTypeID_section
	SET @ParameterIsMandatory = 0
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
	END


	----------------------------------------------------
	-------------------- MAIL --------------------------
	----------------------------------------------------

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent,
		       TemplateTitle = @TemplateTitle,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
GO	
COMMIT
GO
