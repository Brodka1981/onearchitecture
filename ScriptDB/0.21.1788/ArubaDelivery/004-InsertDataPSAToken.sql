USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].PSAToken WHERE [Type] = 'Access')
	BEGIN
		INSERT INTO [dbo].PSAToken
				   ([Type], [Value])
			 VALUES
				   ('Access', NULL)
	END

IF NOT EXISTS (SELECT * FROM [dbo].PSAToken WHERE [Type] = 'Refresh')
	BEGIN
		INSERT INTO [dbo].PSAToken
				   ([Type], [Value])
			 VALUES
				   ('Refresh', NULL)
	END
