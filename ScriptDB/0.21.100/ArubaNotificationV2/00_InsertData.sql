SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS (SELECT * FROM [ParameterTypes] WHERE [ParameterTypeID] = 10)
BEGIN
	
	INSERT INTO [ParameterTypes] ([ParameterTypeID], [TypeName], [CreatedOnUtc], [CreatedBy])
	VALUES
	(10, 'section', GETUTCDATE(), 'system')	
	
	/* Inverto i parameter */
	UPDATE [ParameterTypes] SET [TypeName] = 'string' WHERE [ParameterTypeID] = 1
	UPDATE [ParameterTypes] SET [TypeName] = 'int' WHERE [ParameterTypeID] = 2

	UPDATE [Parameters] SET [ParameterTypeID] = 10 WHERE [ParameterTypeID] = 1
	UPDATE [Parameters] SET [ParameterTypeID] = 1 WHERE [ParameterTypeID] = 2
	UPDATE [Parameters] SET [ParameterTypeID] = 2 WHERE [ParameterTypeID] = 10

END
GO


IF NOT EXISTS (SELECT * FROM [ServiceTypes] WHERE [ServiceTypeID] = 0)
BEGIN
	
	SET IDENTITY_INSERT [ServiceTypes] ON;


	INSERT INTO [ServiceTypes] ([ServiceTypeID],[ServiceTypeCode],[Description],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy])
	VALUES (0,'_COMMON_','Generic Service Type
	(use for common Templates)',GETUTCDATE(),'system',NULL,NULL)


	SET IDENTITY_INSERT [ServiceTypes] OFF;

END
GO

COMMIT
GO
