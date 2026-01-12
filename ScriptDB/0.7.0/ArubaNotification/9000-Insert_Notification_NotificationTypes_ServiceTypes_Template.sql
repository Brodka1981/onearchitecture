SET XACT_ABORT ON
BEGIN TRANSACTION

USE [ArubaNotification]
GO

DECLARE @CreatedBy nvarchar(50) = N'system'
DECLARE @NotificationTypeID INT = 21
DECLARE @NotificationID INT
DECLARE @LanguageID INT
DECLARE @ChannelID INT
DECLARE @StringParameterTypeID INT

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[NotificationTypes] WHERE NotificationTypeID = @NotificationTypeID AND NotificationTypeDescription = N'Contact Request')
	INSERT INTO [dbo].[NotificationTypes] (NotificationTypeID, NotificationTypeDescription) VALUES (@NotificationTypeID, N'Contact Request')
	
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Notification] WHERE NotificationTypeID = @NotificationTypeID AND CompanyID = 1 AND BrandID = 2 AND ProductID is null AND ProductFamilyID is null AND Description = N'Contact Request')
	INSERT INTO [dbo].[Notification] (Description, CompanyID, NotificationTypeID, ProductFamilyID, ProductID, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy, ServiceTypeID, BrandID) 
	VALUES (N'Contact Request', 1, @NotificationTypeID, NULL, NULL, GETDATE(), @CreatedBy, NULL, NULL, NULL, 2)

SELECT @NotificationID = NotificationID FROM [dbo].[Notification] WHERE NotificationTypeID = @NotificationTypeID AND CompanyID = 1 AND BrandID = 2 AND ProductID is null AND ProductFamilyID is null AND Description = N'Contact Request'
SELECT @LanguageID = LanguageID FROM [dbo].[Languages] WHERE LOWER([ArubaNotification].[dbo].[Languages].[IsoCode]) = 'it'
SELECT @ChannelID = ID FROM [dbo].[DeliveryChannels] WHERE Name = N'Mail'


IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[NotificationTemplate] WHERE NotificationID = @NotificationID AND LanguageID = @LanguageID AND ChannelID = @ChannelID AND MailFormat = N'Html')
INSERT INTO [dbo].[NotificationTemplate] (NotificationID, LanguageID, ChannelID, TemplateContent, TemplateTitle, MailFormat) 
	VALUES (@NotificationID, @LanguageID, @ChannelID, '@FIRSTBODYLINE@ @CONTACTNAME@<br/>Motivazione della richiesta: @REASON@<br/>@ADDITIONALINFO@<br/>Id Cliente: @CUSTOMERCODE@<br/>Username: @USERNAMES@<br/>Telefono: @PHONENUMBER@<br/>Email: @EMAIL@<br/>', '@MAILSUBJECT@', 'Html')
ELSE
	UPDATE [dbo].[NotificationTemplate] SET TemplateContent = '@FIRSTBODYLINE@ @CONTACTNAME@<br/>Motivazione della richiesta: @REASON@<br/>@ADDITIONALINFO@<br/>Id Cliente: @CUSTOMERCODE@<br/>Username: @USERNAMES@<br/>Telefono: @PHONENUMBER@<br/>Email: @EMAIL@<br/>',
		TemplateTitle = '@MAILSUBJECT@' WHERE NotificationID = @NotificationID AND LanguageID = @LanguageID AND ChannelID = @ChannelID AND MailFormat = N'Html'

SELECT @StringParameterTypeID = ParameterTypeID FROM [dbo].[ParameterTypes] WHERE Description = N'string'

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'CONTACTNAME' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'CONTACTNAME', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'PHONENUMBER' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'PHONENUMBER', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'EMAIL' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'EMAIL', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'MAILSUBJECT' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'MAILSUBJECT', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'FIRSTBODYLINE' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'FIRSTBODYLINE', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'REASON' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'REASON', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)

IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'CUSTOMERCODE' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'CUSTOMERCODE', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'USERNAMES' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'USERNAMES', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)
IF NOT EXISTS (SELECT TOP 1 1 AS 'X' FROM [dbo].[Parameters] WHERE NotificationID = @NotificationID AND ParameterName = N'ADDITIONALINFO' AND ParameterTypeID = @StringParameterTypeID)
	INSERT INTO [dbo].[Parameters] (NotificationID, ParameterName, ParameterTypeID, IsMandatory, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy) 
	VALUES (@NotificationID, N'ADDITIONALINFO', @StringParameterTypeID, 1, GETDATE(), @CreatedBy, NULL, NULL)

COMMIT