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
    SET @notificationTypeId = 156
    SET @NotificationName = 'DcService Next AutoRenew Reminder'
    SET @LanguageCode = 'it'
    SET @TemplateTitle = 'Avviso prossimo rinnovo automatico del server @SERVICENAME@'
    SET @TemplateContent = '<html><head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>Avviso prossimo rinnovo automatico del server @SERVICENAME@</title>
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
														ti informiamo che tra @DAYS@ giorni provvederemo a rinnovare automaticamente il tuo server @SERVICENAME@, attraverso la modalità di pagamento da te impostata.<br /><br />
														Data di scadenza del server: @EXPIREDATE@.<br /><br />
														Riceverai una conferma non appena il tuo server sarà stato rinnovato.<br />
														<hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #ebebeb;">
														<p>Nel caso in cui il pagamento automatico tramite il servizio di rinnovo automatico non dovesse andare a buon fine (perchè, ad esempio, la tua carta di credito è scaduta o il tuo credito PayPal è insufficiente), riceverai un''apposita comunicazione. In tal caso, dovrai provvedere a rinnovare il tuo server manualmente per evitare che, alla scadenza, il tuo server venga disconnesso.</p>
														<hr style="height: 1px; border: 0px; border-color: #EBEBEB; border-style: solid; border-top-width: 1px; background-color: #ebebeb;">
														<p>In ogni momento, attraverso la tua Area Clienti personale, puoi verificare e modificare le impostazioni del servizio di rinnovo automatico. Puoi anche disattivare questa funzionalità in qualsiasi momento.</p>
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
	
	--EXPIREDATE
	SET @ParameterName = 'EXPIREDATE'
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

	--DAYS
    SET @ParameterName = 'DAYS'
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