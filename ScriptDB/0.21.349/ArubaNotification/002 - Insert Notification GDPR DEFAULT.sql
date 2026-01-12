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
     
	 --AttachmentPaths??
	 
	 
	 
    --Parameters
    SET @modifiedBy = N'system'
    SET @defaultSender = N'Aruba <comunicazioni@staff.aruba.it>'
    SET @notificationTypeId = 143
    SET @NotificationName = 'Account Registration GDPR Mail'
    SET @LanguageCode = 'default'
    SET @TemplateTitle = 'Summary of the consent for processing of your personal data'
    SET @TemplateContent = '<!DOCTYPE html>
<html>
    <head>
        <meta http-equiv="content-type" content="text/html; charset=UTF-8">
        <meta charset="utf-8">
        <title>ARUBA.IT</title>
    </head>
    <body style="padding: 0px; margin: 0px;" bgcolor="#f2f2f1">
    	<!-- Newsletter -->
        <div style="width: 100%; border:0; background-color:#f2f2f1;">
            <!-- -->
            <div style="color: #222; font-size:16px; text-align: center; border:0; font-family''Segoe'', ''Segoe UI'', Verdana, sans-serif;">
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
                                                    <a href="https://www.aruba.it/en/home.aspx" target="_blank" class="logo-link">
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
                                                <td style="font-family: "Segoe", "Segoe UI", Verdana, sans-serif">
                                                    <!-- Inizio testo -->

                                                    <p>Dear Customer,<br>
                                                      
													Attached to this email you will find the privacy policy on the processing of personal data provided by Aruba S.p.A. to its customers in compliance with EU Regulation no. 679/2016 (GDPR).<br/>
													Please note that this policy is always available at the following <a href="@LINK@" target="_blank">link</a>.</p>

                                                      <p>Here below is a summary along with the consent for processing of your personal data that you provided through the website you visited.</p>

                                                      <p><ul>
                                                        <li>Consent to the processing of my personal data for the purposes indicated in the privacy policy: {T=True} YES {/T}{T=False} NO {/T};</li>
                                                        <li>Consent to the processing of my personal data for marketing purposes: {M=True} YES {/M}{M=False} NO {/M};</li>
                                                        <li>Consent to the processing of my personal data for profiling purposes: {P=True} YES {/P}{P=False} NO {/P}.</li>
                                                      </ul></p>

                                                      <p>For further details or clarification, our <a href="https://assistenza.aruba.it/en" target="_blank">Support</a> is at your complete disposal.</p>
                                                    <!-- Fine Testo -->
                                                    <!-- signature -->
                                                    <div style="color: #666;font-size:13px;font-style:italic;">
                                                        <p> </p>
                                                        <p>Kind regards <br>                                                   _____________________________________________
                                                        <br>
														<strong>Customer Care Aruba S.p.A.</strong>
                                                        <br>
                                                        <br>
                                                        <a href="https://www.aruba.it/en/home.aspx" target="_blank" style="color: #035791;">www.aruba.it</a>
                                                        <br>
                                                        <a href="https://support.aruba.it" target="_blank" style="color: #035791;">support.aruba.it</a>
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
                                      <p> </p>
                                      </td>
                                    <td style="padding:15px 0; text-align:center; font-size:12px; font-family:''Segoe'', ''Segoe UI'', Verdana, sans-serif;"><span>Copyright ©@ANNOCOPYRIGHT@ Aruba S.p.A. - P.I. 01573850516 - All rights reserved - </span></td>
                                    </tr>
                                    <tr>
                                      <td style="padding:0; height:22.5px">
                                      <p> </p>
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
	
	--ANNOCOPYRIGHT
    SET @ParameterName = 'ANNOCOPYRIGHT'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	SET @ParameterName = 'LINK'
    SET @ParameterTypeId = @insertedParameterTypeID_string
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	
	SET @ParameterName = 'COMPANY_SIGNATURE_SECTION'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 1
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
     
    --GDPR_CONTRACT_SIGNATURE_ INFORMATIVA
    SET @ParameterName = 'T'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 0
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	--GDPR_CONTRACT_SIGNATURE_ MAGGIORE ETA
    SET @ParameterName = 'E'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 0
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	--GDPR_CONTRACT_SIGNATURE_MARKETING
    SET @ParameterName = 'M'
    SET @ParameterTypeId = @insertedParameterTypeID_section
    SET @ParameterIsMandatory = 0
    IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = @ParameterName)
    BEGIN
        INSERT INTO [dbo].[Parameters]
        VALUES (@insertedNotificationId, @ParameterName, @ParameterTypeId, @ParameterIsMandatory, GETDATE(), @modifiedBy, null, null)
    END
	--GDPR_CONTRACT_SIGNATURE_PROFILAZIONE
    SET @ParameterName = 'P'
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