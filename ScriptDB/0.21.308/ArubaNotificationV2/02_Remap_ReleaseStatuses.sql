SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM [ReleaseStatuses] WHERE [StatusID] = 4)
BEGIN
	
	UPDATE [ReleaseStatuses] 
	SET [Name] = 'ScriptGenerated'
	WHERE [StatusID] = 3

	INSERT INTO [ReleaseStatuses] ([StatusID], [Name]) VALUES (4, 'Released')
	
	UPDATE [Releases]
	SET [StatusID] = 4
	WHERE [StatusID] = 3

END
GO


COMMIT
GO
