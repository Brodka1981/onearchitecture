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
	SET @notificationTypeId = 85

	DECLARE @NotificationTypeDesc NVARCHAR(255) = N'Cloud Send Voucher'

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

	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = N'Here''s your Aruba Cloud Voucher! Redeem it Now.'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = N'<!DOCTYPE html>   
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
                                    <td style="padding: 0px 0px; text-align: center;">                  <a href="@COMPANY_MAIN_WEBSITE@" class="logo-link">                   <img src="https://www.cloud.it/images/companylogo.aspx" width="160px" alt="Aruba Cloud">                   </a>                  </td>
                                    <td style="padding:15px 0"/>                 
                                 </tr>
                              </tbody>
                           </table>
                        </div>
                        <!-- # Header -->              <!-- Content page -->              
                        <div align="center">
                           <table style="background-color:#fff; width: 600px; margin: 0 auto; text-align: left; border:0; padding: 20px; border: 1px solid #dfdfdf;">
                              <tbody>
                                 <tr>
                                    <td style="font-family:Segoe, Segoe UI, Verdana, sans-serif">
                                       <!-- -->                     
                                       <p>Thank you for choosing Aruba Cloud! We are giving you a voucher worth <span style="padding: 0px;">€ @VOUCHERVALUE@</span>, which you can use to try out our Cloud services.<br>                    </p>
                                       <p>                     <span style="padding: 2px;">VOUCHER CODE: <strong>@VOUCHERCODE@</strong>                     </span>                    </p>
                                       <p>It''s quick and easy to activate your voucher:</p>
                                       <ul style="font-style:italic;">
                                          <li>    Copy the code shown above.</li>
                                          <li>Go to the Aruba Cloud site, choose your language and start the purchase process.</li>
                                          <li>Complete the process by providing the requested information.</li>
                                       </ul>
                                       <p>By activating your voucher you will be able to top-up your credit to use for any of our Cloud services.</p>
                                       <!-- -->                      
                                       <p>&nbsp;</p>
                                       <hr>
                                       <div style="color:#000; font-size: 14px;">
                                          <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Our Cloud solutions</h3>
                                          <p>                       <strong>                        <u>Aruba Cloud Computing</u>                      
                                           </strong>: a range of services that let you create, activate and manage individual Virtual Machines or complex infrastructures in our data centers in Europe, maintaining complete control over resources including vCPUs, RAM and disk space.<br>                        
                                           <br>                         
                                           <strong>                          <u>Aruba Cloud Object Storage</u>                         </strong>: 
                                           the secure, reliable, flexible solution for creating and managing storage space where you can store all the data you want. 
                                           You can choose between a pay-per-use or package plan as well as the geographical location of your data.<br>                          
                                           <br>                           <strong>                            <u>Aruba Cloud Backup</u>                           </strong>: 
                                           the perfect solution for securely managing and maintaining your backups in accordance with your disaster recovery policies.<br> 
                                       <br>                             <strong>                              <u>Aruba Cloud Monitoring</u>                             </strong>: the solution that lets you monitor all of your websites, Cloud Servers and Dedicated Servers, whether they are housed in Aruba Cloud''s data centers, or with other suppliers.<br>                              <br>                               <em>For useful information on how to create and manage your Cloud servers, activate the Object Storage service and register domains or for specialized consultations, please see our <a href="http://kb.cloud.it/computing.aspx?lang=@USER_LANG@" style="color: #035791;">guides</a>                               </em>                              </p>
                                       </div>
                                       <!-- -->                             
                                       <p>&nbsp;</p>
                                       <hr>
                                       <div style="color:#000; font-size: 14px;">
                                          <h3 style="color: #0397d6; border-bottom: 1px solid #eee;">Cloud Customer Care at your service</h3>
                                          <p>By signing in with your Aruba username and password, you can open a ticket at any time and send your technical questions straight to our Customer Care team. </p>
                                       </div>
                                       <!-- signature -->                              
                                       <div style="color: #666;font-size:13px;font-style:italic;">                               @COMPANY_SIGNATURE@                              </div>
                                       <!-- # signature -->                             
                                    </td>
                                 </tr>
                                 <tr>                              </tr>
                              </tbody>
                           </table>
                        </div>
                        <!-- # Content -->                         <!-- Footer -->                         
                        <div align="center">
                           <table class="MsoNormalTable" style="width:450.0pt" border="0" cellpadding="0" cellspacing="0" width="600">
                              <tbody>
                                 <tr>
                                    <td style="padding:0; height:22.5px">
                                       <p>&nbsp;</p>
                                    </td>
                                 </tr>
                                 <tr>
                                    <td style="padding:15px 0; text-align:center; font-size:12px; font-family:Segoe, Segoe UI, Verdana, sans-serif">                              <img src="https://www.aruba.it/images/layout/logo_pixelperfect.aspx" alt="logo" style="vertical-align: middle;">                               <br>                                <span>Copyright ©2016 Aruba S.p.A.- P.I. 01573850516 - All rights reserved - </span>                               </td>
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


	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = @TemplateTitle_DEFAULT
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = @TemplateContent_DEFAULT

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
	set @TemplateTitle_ES = @TemplateTitle_DEFAULT
	
	declare @TemplateContent_ES nvarchar(max)
	set @TemplateContent_ES = @TemplateContent_DEFAULT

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
	set @TemplateTitle_EN = @TemplateTitle_DEFAULT
	
	declare @TemplateContent_EN nvarchar(max)
	set @TemplateContent_EN = @TemplateContent_DEFAULT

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
	set @TemplateTitle_FR = @TemplateTitle_DEFAULT
	
	declare @TemplateContent_FR nvarchar(max)
	set @TemplateContent_FR = @TemplateContent_DEFAULT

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
	----------------- SMS DEFAULT ---------------------
	----------------------------------------------------
	
	declare @SmsTemplateTitle_DEFAULT nvarchar(max)
	set @SmsTemplateTitle_DEFAULT = N'Invio sms voucher cloud normale'

	declare @SmsTemplateContent_DEFAULT nvarchar(max)
	set @SmsTemplateContent_DEFAULT = N'Thank you for choosing Aruba Cloud services. You have been awarded a voucher worth @VOUCHERVALUE@ Euro, CODE: @VOUCHERCODE@ activate it here: www.arubacloud.com/voucher'

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_Default AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_Default, @smsDeliveryChannelID,'Html',@SmsTemplateTitle_DEFAULT,@SmsTemplateContent_DEFAULT )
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
	----------------- SMS IT ---------------------
	----------------------------------------------------

	declare @SmsTemplateTitle_IT nvarchar(max)
	set @SmsTemplateTitle_IT = @SmsTemplateTitle_DEFAULT

	declare @SmsTemplateContent_IT nvarchar(max)
	set @SmsTemplateContent_IT = @SmsTemplateContent_DEFAULT

	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @smsDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @smsDeliveryChannelID,'PlainText',@SmsTemplateTitle_IT,@SmsTemplateContent_IT )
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
	set @SmsTemplateTitle_FR = @SmsTemplateTitle_DEFAULT

	declare @SmsTemplateContent_FR nvarchar(max)
	set @SmsTemplateContent_FR = @SmsTemplateContent_DEFAULT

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
	set @SmsTemplateTitle_ES = @SmsTemplateTitle_DEFAULT

	declare @SmsTemplateContent_ES nvarchar(max)
	set @SmsTemplateContent_ES = @SmsTemplateContent_DEFAULT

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
