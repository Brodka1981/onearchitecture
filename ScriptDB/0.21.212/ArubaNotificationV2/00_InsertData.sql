SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM [ParameterTypes] WHERE [ParameterTypeID] = 11)
BEGIN
	
	INSERT INTO [ParameterTypes] ([ParameterTypeID], [TypeName], [CreatedOnUtc], [CreatedBy])
	VALUES
	(11, 'array', GETUTCDATE(), 'system')

END
GO

COMMIT
GO
