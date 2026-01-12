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
	
	DECLARE @mailDeliveryChannelID int
	SET @mailDeliveryChannelID = 1
	
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	-----------------------------------------------------------------------		
	---------- Commercial Contract Orders Saved Upgrade -------------------
	-----------------------------------------------------------------------		
	    --CommercialContractsExpiredInternal = 43
        
	DECLARE @notificationTypeId int
	SET @notificationTypeId = 43
    
    DECLARE @NotificationTypeOldDescription varchar(100)
	SET @NotificationTypeOldDescription = N'Commercial Contract Expired Internal'
	
	
	DECLARE @NotificationTypeDescription varchar(100)
	SET @NotificationTypeDescription = N'Commercial Contract Expired Disable Services'
      
	IF EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId and NotificationTypeDescription=@NotificationTypeOldDescription )
	BEGIN
		update [NotificationTypes] set NotificationTypeDescription=@NotificationTypeDescription WHERE NotificationTypeID=@notificationTypeId and NotificationTypeDescription=@NotificationTypeOldDescription 
	END  
	  
	DECLARE @companyId int
	SET @companyId = 1

	DECLARE @brandId int
	SET @brandId = 2
	
	-- Notification Type check
	IF EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId and NotificationTypeDescription<>@NotificationTypeDescription )
	BEGIN
		RAISERROR ('NotificationTypes - Atttenzione, esiste gia un NotificationTypes con questi IDNotificationTypes ma con descrizione differente',19,19);
	END

	-- Notification Type
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeID=@notificationTypeId)
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (@notificationTypeId, @NotificationTypeDescription )
	END
	
	-- Notification
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (@NotificationTypeDescription, @companyId, @brandId, @notificationTypeId, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = @notificationTypeId AND CompanyID = @companyId AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
		IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationID=@insertedNotificationId and Description=@NotificationTypeOldDescription )
		BEGIN
			update [Notification] set Description=@NotificationTypeDescription WHERE NotificationID=@insertedNotificationId and Description=@NotificationTypeOldDescription  
		END  
	END
	
	-- Parameters

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'DAYS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'DAYS', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EXPIRATIONDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EXPIRATIONDATE', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END


	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CONTRACTCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CONTRACTCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'LOGIN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'LOGIN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'RAGIONESOCIALE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'RAGIONESOCIALE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PARTITAIVA')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PARTITAIVA', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	declare @TemplateTitle nvarchar(max)
	set @TemplateTitle = 'Commercial Contracts - Disattivazione servizi contratto @CONTRACTCODE@'
	
	declare @TemplateContent nvarchar(max)
	set @TemplateContent = '
	<!DOCTYPE html>

<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="utf-8" />
    <title></title>

    <style>
        .cGrid {
                font-size: 14px;
                border-collapse: collapse;
                border: 1px solid gray;
                min-width: 500px;
            }

            .cGrid caption {
                font-size: 17px;
                font-weight: bold;
                padding: 10px;
                background-color: white;
                color: black;
            }

            .cGrid th, .cGrid td {
                max-width: 350px;
                overflow: hidden;
                text-overflow: ellipsis;
                white-space: nowrap;
            }

            .cGrid thead th {
                background-color: #f1f1f1;
                color: black;
                font-weight: bold;
                text-transform: capitalize;

                border: 1px solid gray;
                border-bottom: 2px solid black;
                padding: 5px;
            }

            .cGrid tbody td {
                border: 1px dotted #666;
                padding: 5px;
            }

            .cGrid tbody td:nth-child(3), .cGrid tbody td:nth-child(4) {
                text-align: right;
            }
            

            .cGrid tfoot th {
                border: 1px dotted #666;
                padding: 5px;

                background-color: #f1f1f1;
                text-align: right;
            }

    </style>
</head>
<body>

Il contratto @CONTRACTCODE@ 
<br/>del cliente @LOGIN@ @RAGIONESOCIALE@ @PARTITAIVA@
<br/>è scaduto e non è stato rinnovato, procedere alla disattivazione dei servizi.
<br/>Data scadenza contratto: @EXPIRATIONDATE@

<br/><br/>Saluti


</body>
</html>
'

	-- Template
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[MailFormat],[TemplateTitle] ,[TemplateContent] )
		VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID,'Html',@TemplateTitle,@TemplateContent )
	END	
	ELSE
	BEGIN		
		UPDATE NotificationTemplate
		   SET TemplateContent = @TemplateContent,
		       TemplateTitle = @TemplateTitle,
			   MailFormat = 'Html'
		 WHERE [NotificationID] = @insertedNotificationId 
		   AND [LanguageID] = @languageID_IT 
		   AND [ChannelID] =  @mailDeliveryChannelID
	END
	
	
	

GO	
COMMIT
GO
