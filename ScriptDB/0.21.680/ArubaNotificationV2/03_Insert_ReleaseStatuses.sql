SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM [ReleaseStatuses]	WHERE [StatusID] = 5)
BEGIN
	INSERT INTO [ReleaseStatuses] ([StatusID], [Name]) VALUES (5, 'Aborted')
END
GO

COMMIT
GO
