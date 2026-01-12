USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	
	DECLARE @languageID_IT int
	SET @languageID_IT = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it')
	
	DECLARE @languageID_Default int
	SET @languageID_Default = (select [ArubaNotification].[dbo].[Languages].[LanguageID] from [ArubaNotification].[dbo].[Languages] where LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'default')
	
	-- (1 -> MAIL - 2 -> SMS)
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')

	-----------------------------------------------------
	---------- SSL DV Certificate Installed -------------
	-----------------------------------------------------
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 105

	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	declare @notificationId int
	Select @notificationId = NotificationId from [dbo].[Notification]
	where NotificationTypeId = @notificationTypeId
	

	----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = '@NOMEDOMINIO@: Conferma installazione certificato SSL DV'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,<br/>
ti informiamo che il certificato SSL DV è stato correttamente generato e installato sul tuo sito con dominio @NOMEDOMINIO@.<br/>
<br/>
Ti ricordiamo che, grazie al certificato, il tuo sito adesso è raggiungibile con protocollo di comunicazione sicura su Internet (https). Per consentire un accesso sicuro a tutti i tuoi utenti ti consigliamo anche di fornire sempre il link del tuo sito completo di https: https://@NOMEDOMINIO@<br/>
<br/>
In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.<br/>
<br/>
<a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl.aspx">Consulta la nostra guida</a> per maggiori informazioni.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________<br/>
'

	
UPDATE NotificationTemplate
   SET TemplateContent = @TemplateContent_IT,
	   TemplateTitle = @TemplateTitle_IT,
	   MailFormat = 'Html'
 WHERE [NotificationID] = @notificationId 
   AND [LanguageID] = @languageID_IT 
   AND [ChannelID] =  @mailDeliveryChannelID

	
	----------------------------------------------------
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT = '@NOMEDOMINIO@: Conferma installazione certificato SSL DV'
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = '
Gentile Cliente,<br/>
ti informiamo che il certificato SSL DV è stato correttamente generato e installato sul tuo sito con dominio @NOMEDOMINIO@.<br/>
<br/>
Ti ricordiamo che, grazie al certificato, il tuo sito adesso è raggiungibile con protocollo di comunicazione sicura su Internet (https). Per consentire un accesso sicuro a tutti i tuoi utenti ti consigliamo anche di fornire sempre il link del tuo sito completo di https: https://@NOMEDOMINIO@<br/>
<br/>
In qualunque momento potrai disattivare o revocare il certificato accedendo al pannello di controllo con le tue credenziali.<br/>
<br/>
<a href="http://guide.hosting.aruba.it/servizi-aggiuntivi/certificato-ssl.aspx">Consulta la nostra guida</a> per maggiori informazioni.<br/>
<br/>
<br/>
Cordiali Saluti<br/>
___________________________<br/>
Customer Care Aruba S.p.A.<br/>
<a href="http://www.aruba.it/">www.aruba.it</a><br/>
assistenza.aruba.it<br/>
___________________________<br/>
'

	

	UPDATE NotificationTemplate
	   SET TemplateContent = @TemplateContent_DEFAULT,
		   TemplateTitle = @TemplateTitle_DEFAULT,
		   MailFormat = 'Html'
	 WHERE [NotificationID] = @notificationId 
	   AND [LanguageID] = @languageID_Default 
	   AND [ChannelID] =  @mailDeliveryChannelID
	

GO	
COMMIT
GO
