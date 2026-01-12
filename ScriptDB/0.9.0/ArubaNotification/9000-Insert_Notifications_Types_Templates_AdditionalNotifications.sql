SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]

	GO

	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
    
    DECLARE @orderSavedNotificationID INT
    SET @orderSavedNotificationID = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 18 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
    
    DECLARE @managedOrderSavedNotificationID INT
    SET @managedOrderSavedNotificationID = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 20 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	

    
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Promotional Cloud Email Existing CloudAccount')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (22, N'Promotional Cloud Email Existing CloudAccount')
	END	
    
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Promotional Cloud Email Not Existing CloudAccount')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (23, N'Promotional Cloud Email Not Existing CloudAccount')
	END	
    
		
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 22 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Promotional Cloud Email Existing CloudAccount', 1, 2, 22, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 22 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
    
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent],[MailFormat])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Metti al sicuro e monitora il tuo server con i servizi di Aruba Cloud', 'Gentile cliente,<br />
hai bisogno di un servizio di <b>backup</b> o <b>monitoraggio</b> per il tuo server dedicato?<br />
<br />
Grazie al tuo account Aruba Cloud, potrai attivare i servizi di Backup e Monitoring anche sul tuo server dedicato direttamente dal tuo pannello di controllo Cloud.<br />
<br />
Con il servizio di Cloud Backup potrai <b>schedulare backup periodici</b>, mentre con il servizio di Monitoring potrai controllare e monitorare tutti i servizi e le risorse del tuo server attraverso <b>notifiche email o SMS</b>.<br />
<br />
Attivare i due servizi è semplice, ti basterà accedere al tuo <a href="https://admin.services.cloud.it" target="_blank">Pannello di Controllo Cloud</a>.<br />
<br />
La sicurezza ed il monitoraggio del tuo server sono importanti per il tuo business. <a href="https://admin.services.cloud.it" target="_blank">Attiva</a> subito il Backup e Monitoring del tuo server dedicato.<br />
<br />
<br />
<br />
<br />
Se hai bisogno di maggiori dettagli sui servizi di Backup e Monitoring, puoi trovare molte utili informazioni all’interno delle nostre <a href="http://kb.cloud.it/home.aspx" target="_blank">guide</a>.', 'Html')
	END	
    
	IF NOT EXISTS (SELECT * FROM [dbo].[AdditionalNotifications] WHERE [AdditionalNotificationID] = @insertedNotificationId AND [MasterNotificationID] = @orderSavedNotificationID)
	BEGIN
        INSERT INTO [dbo].[AdditionalNotifications] ([MasterNotificationID],[AdditionalNotificationID],[MustHavePrvCons],[ValidIf],[NotValidIf],[StartDate],[EndDate])
		VALUES (@orderSavedNotificationID, @insertedNotificationId, 1, 'CLOUDACCOUNT', NULL, '2015-01-01', '2020-01-01')
	END	
    
	IF NOT EXISTS (SELECT * FROM [dbo].[AdditionalNotifications] WHERE [AdditionalNotificationID] = @insertedNotificationId AND [MasterNotificationID] = @managedOrderSavedNotificationID)
	BEGIN
        INSERT INTO [dbo].[AdditionalNotifications] ([MasterNotificationID],[AdditionalNotificationID],[MustHavePrvCons],[ValidIf],[NotValidIf],[StartDate],[EndDate])
		VALUES (@managedOrderSavedNotificationID, @insertedNotificationId, 1, 'CLOUDACCOUNT', NULL, '2015-01-01', '2020-01-01')
	END	
    
    
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 23 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Promotional Cloud Email Not Existing CloudAccount', 1, 2, 23, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 23 AND CompanyID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent],[MailFormat])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Metti al sicuro e monitora il tuo server con i servizi di Aruba Cloud', 'Gentile cliente,<br />
grazie per aver scelto un server dedicato Aruba!<br />
Hai già pensato a come mettere al sicuro e monitorare il tuo server?<br />
<br />
Con il nostro servizio di Cloud Backup potrai <b>schedulare backup periodici</b> del tuo server dedicato, mentre attraverso il servizio di Monitoring potrai controllare e monitorare tutti i servizi e le risorse del tuo server attraverso <b>notifiche email o SMS</b>.<br />
<br />
Solo per te che hai acquistato un nostro server dedicato in <b>omaggio un voucher dal valore di 10€</b>.<br />
Accedi a Cloud.it, registrati e prova subito i servizi di Backup e di Monitoring usando il codice voucher.<br />
<br />
Attivare i due servizi è semplice:
<ul>
<li>Vai al sito <a href="https://admin.services.cloud.it" target="_blank">cloud.it</a>;</li>
<li>Inserisci il codice voucher “<b>OMOER3UZLM</b>”;</li>
<li>Iscriviti e crea un nuovo account Cloud;</li>
<li>Accedi al <a href="https://admin.services.cloud.it" target="_blank">Pannello di Controllo</a>;</li>
<li>E attiva i servizi di Backup e Monitoring.</li>
</ul>
La sicurezza ed il monitoraggio del tuo server sono importanti per il tuo business. <a href="https://admin.services.cloud.it" target="_blank">Attiva</a> subito il Backup e Monitoring del tuo server dedicato.<br />
<br />
<br />
<br />
<br />
Se hai bisogno di maggiori dettagli sui servizi di Backup e Monitoring, puoi trovare molte utili informazioni all’interno delle nostre <a href="http://kb.cloud.it/home.aspx" target="_blank">guide</a>.', 'Html')
	END	
    
	IF NOT EXISTS (SELECT * FROM [dbo].[AdditionalNotifications] WHERE [AdditionalNotificationID] = @insertedNotificationId AND [MasterNotificationID] = @orderSavedNotificationID)
	BEGIN
        INSERT INTO [dbo].[AdditionalNotifications] ([MasterNotificationID],[AdditionalNotificationID],[MustHavePrvCons],[ValidIf],[NotValidIf],[StartDate],[EndDate])
		VALUES (@orderSavedNotificationID, @insertedNotificationId, 1, NULL, 'CLOUDACCOUNT', '2015-01-01', '2020-01-01')
	END	
    
	IF NOT EXISTS (SELECT * FROM [dbo].[AdditionalNotifications] WHERE [AdditionalNotificationID] = @insertedNotificationId AND [MasterNotificationID] = @managedOrderSavedNotificationID)
	BEGIN
        INSERT INTO [dbo].[AdditionalNotifications] ([MasterNotificationID],[AdditionalNotificationID],[MustHavePrvCons],[ValidIf],[NotValidIf],[StartDate],[EndDate])
		VALUES (@managedOrderSavedNotificationID, @insertedNotificationId, 1, NULL, 'CLOUDACCOUNT', '2015-01-01', '2020-01-01')
	END	

COMMIT
GO