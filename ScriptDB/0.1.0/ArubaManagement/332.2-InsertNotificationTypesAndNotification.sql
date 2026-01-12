SET XACT_ABORT ON
BEGIN TRANSACTION

	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'

	DECLARE @insertedNotificationTypeId int
	DECLARE @insertedNotificationId int
	DECLARE @insertedParameterTypeID_string int
	DECLARE @insertedParameterTypeID_int int
	DECLARE @insertedParameterTypeID_datetime int
	DECLARE @svcTypeID int
	
-- insert into [NOTF_ParameterTypes]
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'string')
	BEGIN
		INSERT INTO [dbo].[NOTF_ParameterTypes] VALUES (1, N'string', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_string = (SELECT ParameterTypeID FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'string')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'int')
	BEGIN
		INSERT INTO [dbo].[NOTF_ParameterTypes] VALUES (2, N'int', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_int = (SELECT ParameterTypeID FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'int')
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'datetime')
	BEGIN
		INSERT INTO [dbo].[NOTF_ParameterTypes] VALUES (3, N'datetime', GETDATE(), @modifiedBy, null, null)
	END
	SET @insertedParameterTypeID_datetime = (SELECT ParameterTypeID FROM [dbo].[NOTF_ParameterTypes] WHERE Description = N'datetime')
	
-- insert into [NOTF_NotificationTypes]
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_NotificationTypes] WHERE NotificationTypeDescription = N'Service Expiration')
	BEGIN
		INSERT INTO [dbo].[NOTF_NotificationTypes] VALUES (1, N'Service Expiration')
	END
	SET @insertedNotificationTypeId = (SELECT NotificationTypeID FROM [dbo].[NOTF_NotificationTypes] WHERE NotificationTypeDescription = N'Service Expiration')
	
-- insert into [NOTF_Notification] - Dedicated Servers
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'Dedicated Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[NOTF_Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Dedicated Server Expiration', 1, @insertedNotificationTypeId, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [NOTF_Parameters] for Dedicated Servers
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

-- insert into [NOTF_Notification] - VPS
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'VPS Servers')
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[NOTF_Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'VPS Expiration', 1, @insertedNotificationTypeId, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END

-- insert into [NOTF_Parameters] for VPS
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END
	
-- insert into [NOTF_Notification] - Housing
	SET @svcTypeID = (SELECT ServiceTypeID FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'Housing')
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	BEGIN
		INSERT INTO [dbo].[NOTF_Notification] ([Description],[CompanyID],[NotificationTypeID],[ProductFamilyID],[ProductID],[CreatedOnUtc],[CreatedBy],[ServiceTypeID])
		VALUES (N'Housing Expiration', 1, @insertedNotificationTypeId, 4, null, GETDATE(), @modifiedBy, @svcTypeID)
		SET @insertedNotificationId = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		SET @insertedNotificationId = (SELECT NotificationID FROM [dbo].[NOTF_Notification] WHERE NotificationTypeID = 1 AND ProductFamilyID = 4 and ServiceTypeID = @svcTypeID)
	END
	
-- insert into [NOTF_Parameters] for Housing
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ServerName')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ServerName', @insertedParameterTypeID_string, 1, GETDATE(), @modifiedBy, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'OrderID')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'OrderID', @insertedParameterTypeID_int, 1, GETDATE(), @modifiedBy, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [dbo].[NOTF_Parameters] WHERE NotificationID = @insertedNotificationId AND ParameterName = N'ExpirationDate')
	BEGIN
		INSERT INTO [dbo].[NOTF_Parameters]
		VALUES (@insertedNotificationId, N'ExpirationDate', @insertedParameterTypeID_datetime, 1, GETDATE(), @modifiedBy, null, null)
	END

--
COMMIT
GO