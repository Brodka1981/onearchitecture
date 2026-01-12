USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'ServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[ServiceStatuses] WHERE ServiceStatusID = 11)
	BEGIN
		INSERT INTO [dbo].[ServiceStatuses] ([ServiceStatusID], [Name]) VALUES (11, 'ActivatingError')
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[ServiceStatuses] WHERE ServiceStatusID = 12)
	BEGIN
		INSERT INTO [dbo].[ServiceStatuses] ([ServiceStatusID], [Name]) VALUES (12, 'DeactivatingError')
	END
END