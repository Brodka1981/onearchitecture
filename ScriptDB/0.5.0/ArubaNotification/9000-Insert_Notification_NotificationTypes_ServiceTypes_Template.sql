SET XACT_ABORT ON
BEGIN TRANSACTION

	USE [ArubaNotification]

	GO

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
	
-- insert into [ParameterTypes]
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (1, N'string', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (2, N'int', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'int')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	BEGIN
		INSERT INTO [dbo].[ParameterTypes] VALUES (3, N'datetime', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'datetime')
	
-- insert into [NotificationTypes]	- Customer Registration	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Customer Registration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (10, N'Customer Registration')
	END	
		
-- insert into [Notification] - Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 10 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Customer Registration', 4, 1, 10, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 10 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORDRESETTOKEN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORDRESETTOKEN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Customer Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Dati di registrazione a Websolutions.it', 'Gentile @CUSTOMERNAME@,
Grazie per esserti registrato a Websolutions.it.
 
Di seguito i tuoi dati di accesso.
 
Username: @USERNAME@
Password: segui questo link per impostarla -http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@&username=@USERNAME@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	

-- insert into [NotificationTypes] - Password Reset	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Password Reset')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (11, N'Password Reset')
	END	
	
-- insert into [Notification] - Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 11 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Password Reset', 4, 1, 11, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 11 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'PASSWORDRESETTOKEN')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'PASSWORDRESETTOKEN', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Password Reset
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Reimpostazione password Websolutions.it', 'Gentile @CUSTOMERNAME@,
   
Username: @USERNAME@
Password: segui questo link per impostarla -http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@&username=@USERNAME@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	
-- insert into [NotificationTypes] - Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Username Remind')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (12, N'Username Remind')
	END
	
-- insert into [Notification] - Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 12 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Username Remind', 4, 1, 12, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 12 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'USERNAMELIST')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'USERNAMELIST', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Username Remind
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Username di accesso a Websolutions.it', 'Gentile @CUSTOMERNAME@,
 
Di seguito la lista degli username associati ai tuoi dati anagrafici.
 
@USERNAMELIST@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	
-- insert into [NotificationTypes]	- Order Registration	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Order Registration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (13, N'Order Registration')
	END	
		
-- insert into [Notification] - Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 13 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Order Registration', 4, 1, 13, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 13 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERNAME')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERNAME', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERID', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERDATE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERDATE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
		IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ORDERAMOUNT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ORDERAMOUNT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Order Registration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Dati ordine Websolutions.it', 'Gentile @CUSTOMERNAME@,
Grazie per avere effettuato un ordine a Websolutions.it.
 
Di seguito i tuoi dati dell'' ordine.
 
ORDER ID: @ORDERID@
ORDER DATE: @ORDERDATE@
ORDER AMOUNT: @ORDERAMOUNT@
 
Grazie e cordiali saluti.
- Il team Websolutions.it
')
	END	
	

-- insert into [NotificationTypes] - Dedicated Servers
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Service Expiration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (1, N'Service Expiration')
	END	
	
-- insert into [Notification] - Dedicated Servers
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'Dedicated Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Dedicated Server Expiration', 1, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [Parameters] for Dedicated Servers
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [Notification] - VPS
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'VPS Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'VPS Expiration', 1, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [Parameters] for VPS
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [Notification] - Housing
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[ServiceTypes] WHERE ServiceTypeName = N'Housing')
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Housing Expiration', 1, 1, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END
	
-- insert into [Parameters] for Housing
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'Dedicated Servers')
		
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Dedicated Server Expiration'
		END
	
	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'Housing')
			
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'Housing Expiration'
		END

	IF EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration')
		BEGIN
			SET @serviceTypeID  = (SELECT ServiceTypeID FROM ServiceTypes WHERE ServiceTypeName = 'VPS Servers')
			
			UPDATE [dbo].[Notification]
			SET ProductFamilyID = 4, ServiceTypeID = @serviceTypeID 
			WHERE NotificationTypeID = 1 AND Description = 'VPS Expiration'
		END

--



-- insert into [NotificationTypes]	- Contracts Expiration Month Subtemplate	
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration Month Subtemplate')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (14, N'Contracts Expiration Month Subtemplate')
	END	
		
-- insert into [Notification] - Contracts Expiration Month Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 14 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration Month Subtemplate', 4, 1, 14, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 14 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration Month Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Contract mese', 'Mese di @MONTH@')
	END	
    
    
-- insert into [NotificationTypes]	- Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration Contract Subtemplate')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (15, N'Contracts Expiration Contract Subtemplate')
	END	
		
-- insert into [Notification] - Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 15 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration Contract Subtemplate', 4, 1, 15, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 15 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration Contract Subtemplate
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Contract scadenza', '@DESCRIPTION@ scadenza @EXPIRYDATE@')
	END	


-- insert into [NotificationTypes]	- Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Contracts Expiration')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (16, N'Contracts Expiration')
	END	
		
-- insert into [Notification] - Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 16 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Contracts Expiration', 4, 1, 16, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 16 AND CompanyID = 4 AND BrandID = 1 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
    
-- insert into [Parameters] for Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'CUSTOMERCODE')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'CUSTOMERCODE', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MINMONTH')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MINMONTH', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'MAXMONTH')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'MAXMONTH', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
    
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'EXPIRATIONDETAILS')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'EXPIRATIONDETAILS', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NotificationTemplate] for Contracts Expiration
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Avviso di scadenza domini/servizi @CUSTOMERCODE@ nei mesi di @MINMONTH@ - @MAXMONTH@', 'Gentile Cliente,

troverai di seguito il consueto elenco dei servizi in scadenza nei mesi di @MINMONTH@ - @MAXMONTH@.

Ti preghiamo di verificare la situazione e comunicarci tempestivamente eventuali
errori o incongruenze al fine di aggiornare i nostri database.

Eventuali contestazioni successive all''emissione della fattura saranno accolte
previo addebito delle spese da noi sostenute per il rinnovo dei servizi.

@EXPIRATIONDETAILS@


Ti ringraziamo per l''attenzione e rimaniamo a disposizione per qualsiasi chiarimento
al numero: +39 02.39.19.091 in orario 9:00-12:30 / 14:00-18:00 Lun/Ven.

Cordiali Saluti
-------------------------------------------
9Net S.r.l.
Via Caldera, 21
20153 Milano (MI)
TEL. +39 02.39.19.091
Orari: 9:00-12:30 e 14:00-18:00 Lun/Ven
Ticket di Assistenza: http://assistenza.9net.it
FAX +39 02.39.19.09.29  (risposta automatica)
-------------------------------------------')
	END	


-- insert into [NotificationTypes] - Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTypes] WHERE NotificationTypeDescription = N'Order Payment Reminder')
	BEGIN
		INSERT INTO [dbo].[NotificationTypes] VALUES (17, N'Order Payment Reminder')
	END	
	
-- insert into [Notification] - Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[Notification] WHERE NotificationTypeID = 17 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	BEGIN
		INSERT INTO [dbo].[Notification] ([Description],[CompanyID],[BrandID], [NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy])
		VALUES (N'Order Payment Reminder', 4, 1, 17, null, null, GETDATE(), @modifiedBy)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[Notification] WHERE  NotificationTypeID = 17 AND CompanyID = 4 AND ProductID is null AND ProductFamilyID is null and ServiceTypeID is null)
	END
	
-- insert into [Parameters] for Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderSummary')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderSummary', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderDate')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'OrderDate', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'TotalPriceWithVAT')
	BEGIN
		INSERT INTO [dbo].[Parameters]
		VALUES (@insertedNotificationId, N'TotalPriceWithVAT', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NotificationTemplate] for Order Payment Reminder
	IF NOT EXISTS (SELECT * FROM [dbo].[NotificationTemplate] WHERE [NotificationID] = @insertedNotificationId AND [LanguageID] = @languageID_IT AND [ChannelID] =  @mailDeliveryChannelID)
	BEGIN
		INSERT INTO [ArubaNotification].[dbo].[NotificationTemplate] ([NotificationID],[LanguageID],[ChannelID],[TemplateTitle],[TemplateContent])
	   VALUES (@insertedNotificationId, @languageID_IT, @mailDeliveryChannelID, 'Websolutions - Ordini in attesa pagamento', 'Gentile Cliente

ti ringraziamo per aver scelto i servizi offerti da Websolutions.it.

Ti ricordiamo che in data [$OrderDate] sono stati effettuati ordini di servizi di cui non risulta ancora essere  stato effettuato il pagamento.

DETTAGLIO ORDINE:

For each order selected (change placeholder format to comply with Notification subsystem):
[$OrderSummary]
-----------------------------------------------

Costo totale IVA inclusa : [$TotalPriceWithVAT] euro


Ti ricordiamo che tramite accesso autenticato alla tua area riservata https://customerarea.websolutions.it potrai verificare lo stato dei tuoi ordini, effettuare nuovi acquisti, consultare l''elenco dei servizi attivi, scaricare in formato .pdf i documenti contabili e inserire richieste di assistenza.


IMPORTANTE:

Al fine dell''attivazione e'' necessario effettuare il saldo dell''ordine secondo i dati riportati nella presente conferma e, in caso di pagamento a mezzo bonifico o bollettino postale, inviare copia della contabile/ricevuta al numero di fax 02/39190929 o all''indirizzo e-mail amministrazione@9net.it.



MODALITA'' DI PAGAMENTO

Il pagamento puo'' essere effettuato con le seguenti modalita'':

 - Carta di Credito on-line:
       https://customerarea.websolutions.it

 - Bonifico Bancario su C/C n. 615221316408 
	COD. IBAN IT10 A 03069 09586 615221316408 

 - Bonifico Bancario da ESTERO (international bank transfer)
	B.I.C. (SWIFT CODE): BCITIT33597 

 - Paypal
	paypal@9net.it

 - Conto Corrente Postale su C/C n. 615221316408 intestato a 9Net S.r.l.
     Via Caldera 21 - 20153 Milano
     ABI: 03069 CAB: 09586 CIN: A
     c/o BANCA INTESA AG. MILANO 65 


A ricevimento del pagamento verra'' emessa e spedita regolare fattura.


Riceverai  via  email la  conferma  dell''avvenuta  attivazione (24/48 ore circa)  con i relativi dati di accesso ai servizi.


ATTENZIONE
Segui attentamente le modalita'' indicate nella presente conferma per evitare che il servizio richiesto sia evaso in tempi piu'' lunghi del previsto.

Ricordiamo che domini liberi in fase di ordine potrebbero non esserlo al momento dell''effettiva registrazione presso la competente Authority.



Cordiali saluti

-------------------------------------------
9Net S.r.l.
Via Caldera, 21
20153 Milano (MI)
TEL. +39 02.39.19.091
Orari: 9:00-12:30 e 14:00-18:00 Lun/Ven
Ticket di Assistenza: http://assistenza.9net.it
FAX +39 02.39.19.09.29  (risposta automatica)
-------------------------------------------

')
	END	




COMMIT
GO