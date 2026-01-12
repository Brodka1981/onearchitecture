USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND  TABLE_NAME = 'ServiceStatuses')
BEGIN
    IF NOT EXISTS (SELECT * FROM [dbo].[ServiceStatuses] WHERE ServiceStatusID = 23)
	BEGIN
		INSERT INTO [dbo].[ServiceStatuses] ([ServiceStatusID], [Name]) VALUES (23, 'WaitingForDocuments')
	END
END