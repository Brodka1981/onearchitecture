use ArubaNotification

IF NOT EXISTS (SELECT * FROM [dbo].[ParameterTypes] WHERE ParameterTypeID = 10)
BEGIN
	INSERT INTO [dbo].[ParameterTypes]
		(ParameterTypeID,Description,CreatedOnUtc,CreatedBy)
	VALUES (10, 'section', GETDATE(), 'system')
END
