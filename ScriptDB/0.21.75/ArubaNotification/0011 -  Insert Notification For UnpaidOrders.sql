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

	-----------------------------------------------
	--------- Office365 Unpaid Orders  ------------
	-----------------------------------------------
	DECLARE @notificationTypeId int = 113
	DECLARE @notificationTypeDescription Varchar(100) = N'Unpaid Order'
	
	-- (ARUBA)
	DECLARE @companyId int
	SET @companyId = 1

	-- (ARUBA)
	DECLARE @brandId int
	SET @brandId = 2

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @notificationTypeDescription)
	END
	ELSE
	BEGIN
		UPDATE [dbo].[NotificationTypes] SET NotificationTypeDescription = @notificationTypeDescription WHERE NotificationTypeID = @notificationTypeId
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
	
	-- Parameters
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IDMULTIORDINEORIDORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IDMULTIORDINEORIDORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DATAORDINE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DATAORDINE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IMPORTO_TOTALE_CON_IVA')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IMPORTO_TOTALE_CON_IVA', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'IT_RIEPILOGOSERVIZIACQUISTATI')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'IT_RIEPILOGOSERVIZIACQUISTATI', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
		----------------------------------------------------
	-------------------- MAIL IT -----------------------
	----------------------------------------------------

	declare @TemplateTitle_IT nvarchar(max)
	set @TemplateTitle_IT = 'Ordine Nr° @IDMULTIORDINEORIDORDINE@ in Attesa Pagamento'
	
	declare @TemplateContent_IT nvarchar(max)
	set @TemplateContent_IT = '
Gentile Cliente,<br>
<br>
la presente per ricordarLe che in data @DATAORDINE@ &#232; stato effettuato l''ordine Nr&#176; @IDMULTIORDINEORIDORDINE@ per un importo pari a Euro @IMPORTO_TOTALE_CON_IVA@ iva inclusa, ma che al momento lo stesso risulta essere in attesa di pagamento.<br>
<br>
<b>INFORMAZIONI PAGAMENTO</b><br>
Per confermare l''ordine sar&#224; possibile effettuare il pagamento con le modalit&#224; descritte alla pagina:<br>
<a href="http://kb.aruba.it/KB/a1084/tempistiche-accredito-e-registrazione-pagamento.aspx">http://kb.aruba.it/KB/a1084/tempistiche-accredito-e-registrazione-pagamento.aspx</a><br>
<br>
<b>RIEPILOGO ORDINE</b><br>
@IT_RIEPILOGOSERVIZIACQUISTATI@<br>
<br>
<b>IMPORTANTE</b><br>
La presente comunicazione &#232; un avviso automatico da non considerare nel caso in cui il versamento sia gi&#224; stato effettuato e comunicato ad Aruba tramite il sito <a href="http://pagamenti.aruba.it">http://pagamenti.aruba.it</a>.<br>
Ricordiamo che le tempistiche di registrazione del pagamento possono variare in base alla modalit&#224; utilizzata, raggiungendo al massimo circa 7 giorni lavorativi.<br>
<br>
<b>PAGAMENTO ONLINE - CONSIGLIATO!</b><br>
E'' possibile pagare l''ordine online, tramite PayPal al link:<br>
https://pagamenti.aruba.it/riepilogoordine.aspx?idordine=@IDMULTIORDINEORIDORDINE@<br>
oppure tramite Carta di credito all''indirizzo:<br>
http://hosting.aruba.it/Domini/pay.asp?IDOrdine=@IDMULTIORDINEORIDORDINE@<br>
<br>
La registrazione del pagamento &#232; immediata, con notevole risparmio in termini di tempo e senza costi aggiuntivi!<br>
<br>
 <b>ATTENZIONE </b><br>Trascorsi 3 mesi dalla data dell''ordine senza che sia pervenuto il relativo pagamento, Aruba provveder&#224; all''annullamento della richiesta, la quale pertanto, si intender&#224; come mai inoltrata e ricevuta.<br>
 <br>
Cordiali Saluti<br>
_____________________________________________<br>
Customer Care Aruba S.p.A.<br>
<a href=''http://www.aruba.it''>www.aruba.it</a><br>
<a href=''http://assistenza.aruba.it''>assistenza.aruba.it</a><br>
_____________________________________________
'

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
	----------------- MAIL DEFAULT ---------------------
	----------------------------------------------------
	
	declare @TemplateTitle_DEFAULT nvarchar(max)
	set @TemplateTitle_DEFAULT =  @TemplateTitle_IT
	
	declare @TemplateContent_DEFAULT nvarchar(max)
	set @TemplateContent_DEFAULT = @TemplateContent_IT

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
	

GO	
COMMIT
GO
