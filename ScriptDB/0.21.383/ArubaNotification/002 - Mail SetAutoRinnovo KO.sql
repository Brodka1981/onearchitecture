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
    SET @defaultSender = N'Aruba <comunicazioni@staff.aruba.it>'
    SET @notificationTypeId = 151
    SET @NotificationName = 'DcService AutoRenew Set KO'
    SET @LanguageCode = 'it'
    SET @TemplateTitle = 'AVVISO IMPORTANTE:l''attivazione del rinnovo automatico non è andata a buon fine.'
    SET @TemplateContent = '<html><head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>AVVISO IMPORTANTE:l''attivazione del rinnovo automatico non è andata a buon fine.</title>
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

                                                    <p>Gentile cliente,<br/>
														ti informiamo che non è stato possibile impostare il rinnovo automatico del server @SERVICENAME@ a causa di problemi tecnici.<br/><br/>
														Ti invitiamo a contattare il nostro servizio di assistenza che potrà aiutarti a risolvere il problema e ad impostare correttamente il servizio di rinnovo automatico.<br/><br/> </p>

                                                          <p style="text-align: center;">
                                                              </p><table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                                <tbody><tr>
                                                                  <td>
                                                                    <table border="0" cellspacing="0" cellpadding="0" align="center">
                                                                      <tbody><tr>
                                                                        <td bgcolor="#f86313" style="font-family:Segoe, Segoe UI, Verdana, sans-serif; padding: 8px 16px 8px 16px; -webkit-border-radius:3px; border-radius:3px" align="center"><a href="https://assistenza.aruba.it/it" target="_blank" title="" style="font-size: 16px; font-weight: bold; color: #ffffff; text-decoration: none; display: inline-block;">APRI UN TICKET</a></td>
                                                                      </tr>
                                                                    </tbody></table>
                                                                  </td>
                                                                </tr>
                                                              </tbody></table>
                                                            <p></p>

                                                            <br>

                                                        <span style="font-size: 20px; color: #f86313; font-weight: bold;">Il tuo server sta scadendo?</span>
														<hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #ebebeb;">
														<p>In attesa di ricevere aiuto per l''impostazione della ricarica automatica del nostro servizio di assistenza, se il tuo server sta per scadere, effettua il rinnovo manualmente dalla tua <a href="https://customerarea.aruba.it">Area Clienti</a>. 
														In questo modo tutti i tuoi servizi resteranno attivi.</p>
														<br/><br/>
														<span style="font-size: 20px; color: #f86313; font-weight: bold;">Il Customer Care al tuo servizio</span>
														<hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #ebebeb;">
														<p>Autenticandoti con login e password Aruba, in ogni momento potrai aprire un ticket e inoltrare le tue richieste direttamente al reparto di competenza.</p>
                                                    <!-- Fine Testo -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p>&nbsp;</p>
                                                        _____________________________________________
                                                        <br>
														<strong>Aruba S.p.A.</strong><br/>
														<strong>Servizio Server Dedicati ed Housing</strong><br/><br/>
														<a href=''http://www.aruba.it''>http://www.aruba.it</a><br/>
														<a href=''http://serverdedicati.aruba.it/''>http://serverdedicati.aruba.it/</a><br/>
														<a href=''http://assistenza.aruba.it/''>http://assistenza.aruba.it/</a><br/>
														<a href=''http://guide.serverdedicati.aruba.it/''>http://guide.serverdedicati.aruba.it/</a><br/>														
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
                                    <td style="padding:15px 0; text-align:center; font-size:12px; font-family: ''Segoe'',''Segoe UI'', Verdana, sans-serif;"><span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A. - P.I. 01573850516 - All rights reserved - </span></td>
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
     
	--NotificationType
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID = @notificationTypeId)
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
	
	--SERVICENAME
    SET @ParameterName = 'SERVICENAME'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	--ANNOCOPYRIGHT
    SET @ParameterName = 'ANNOCOPYRIGHT'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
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