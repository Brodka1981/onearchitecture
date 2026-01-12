USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @notificationTypeId int
	DECLARE @mailDeliveryChannelID int
	declare @TemplateTitle nvarchar(max)		
	declare @TemplateContent nvarchar(max)
	DECLARE @insertedNotificationId int
	DECLARE @notificationTypeName nvarchar(max)
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_section int
	DECLARE @companyId int
	DECLARE @brandId int
	declare @LanguageCode nvarchar(max)		
	declare @ServiceTypeCode nvarchar(max)		
	declare @MailFormat nvarchar(max)	
	DECLARE @languageID int
	DECLARE @serviceTypeID int
	DECLARE @modifiedBy nvarchar(50)
	
	-----------------------SETTINGS------------------------------------------------------------------
	SET @companyId = 1
	SET @brandId = 2	
	SET @modifiedBy = N'system'
	SET @notificationTypeId = 157	
	SET @notificationTypeName = 'Notify Add Device CBA'
	SET @mailDeliveryChannelID = 1
	SET @LanguageCode = 'es'
	SET @MailFormat = 'Html'
	set @TemplateTitle = 'Confirmar registro de forma de pago'
	set @TemplateContent = '<html><head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">        
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <!-- Header -->
                                <div align="center">
                                    <table style="width: 600px;" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>

                                            <tr>
                                                <td style="padding: 0px 0px; text-align: center;">
                                                    <a href="https://www.aruba.it/home.aspx" target="_blank" class="logo-link">
                                                        <img src="https://www.aruba.it/images/layout/logo-aruba-the-web-company.aspx" width="143px" style="margin:15px auto" alt="Aruba.it">
                                                    </a>
                                                </td>
                                                <td style="padding:15px 0;"></td>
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
                                                <td style="font-family:''Segoe'',''Segoe UI'', Verdana, sans-serif;">
                                                    <!-- Inizio testo -->

                                                    <p>Estimado Cliente,<br/>														
                                                    te comunicamos el correcto registro  
													{DEVICE_TYPE_SECTION=1}de la tarjeta de crédito N° @DEVICE_TOKEN_MASK@ {/DEVICE_TYPE_SECTION}
													{DEVICE_TYPE_SECTION=2}de la cuenta PayPal @DEVICE_TOKEN_MASK@ {/DEVICE_TYPE_SECTION}
													{DEVICE_TYPE_SECTION=3}de la tarjeta de crédito N° @DEVICE_TOKEN_MASK@ {/DEVICE_TYPE_SECTION}
													<br/><br/>Para gestionar tus métodos de pago registrados, accede a tu <a href="https://customerarea.aruba.it/start/setLanguage/?languageIsoCode=es">Área Clientes</a> y dirígete a la sección Métodos de Pago (los encontrarás en el menú desplegable en la parte superior derecha, en correspondencia con tu nombre de usuario).
													<br/><br/>Nuestro <a href="https://assistenza.aruba.it/es">servicio de atención al cliente</a> está siempre a tu disposición por cualquier información adicional.

													<!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        <p>Un saludo cordial <br>                                                   _____________________________________________
                                                        <br>
                                                        <strong>Customer Care Aruba S.p.a.</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/" target="_blank" style="color: #035791;">www.aruba.it</a>
                                                        <br>
                                                        <a href="http://assistenza.aruba.it/es" target="_blank" style="color: #035791;">assistenza.aruba.it</a>
														                            <br>
                                                        _____________________________________________
                                                        </p>
                                                    </div>
                                                    <!-- # signature -->
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </div>
                                <!-- # Content -->
                                <!-- Footer -->
                                <div align="center">
                                <table border="0" cellpadding="0" cellspacing="0" style="width:450.0pt" width="600">
                                  <tbody>
                                    <tr>
                                      <td style="padding:0; height:22.5px">
                                      <p>&nbsp;</p>
                                      </td>
                                    <td style="padding:15px 0; text-align:center; font-size:12px; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;"><span>Copyright ©@YEAR_COPYRIGHT@ Aruba S.p.A. - P.I. 01573850516 - Todos los derechos reservados - </span></td>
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

	-----------------------END SETTINGS---------------------------------------------------------------
	
	-----------------------READ DATA------------------------------------------------------------------
	SET @languageID = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = @LanguageCode)	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_section = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'section')
	SET @serviceTypeID = (select ServiceTypeID from ServiceTypes WHERE UPPER(ServiceTypeName) = @ServiceTypeCode)
	SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null)
	-----------------------END READ DATA------------------------------------------------------------------


	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @notificationTypeName)
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@notificationTypeName, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END



	-----------------------	PARAMETERS ---------------------------------------------------------------		

	--DEVICE_TYPE_SECTION
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DEVICE_TYPE_SECTION')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DEVICE_TYPE_SECTION', @insertedParameterTypeID_section, 1, GETDATE(), @modifiedBy, null, null)
	END

	--DEVICE_TOKEN_MASK
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DEVICE_TOKEN_MASK')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DEVICE_TOKEN_MASK', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	--YEAR_COPYRIGHT
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'YEAR_COPYRIGHT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'YEAR_COPYRIGHT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
				
	-----------------------	PARAMETERS ---------------------------------------------------------------
	



	----------------------- NOT TOUCH THIS -----------------------------------------------------------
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
				MailFormat = @MailFormat
			WHERE [NotificationID] = @insertedNotificationId 
			AND [LanguageID] = @languageID 
			AND [ChannelID] =  @mailDeliveryChannelID
	END
	----------------------- NOT TOUCH THIS -----------------------------------------------------------
GO	
COMMIT
GO
