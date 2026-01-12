USE ArubaConfig
GO

BEGIN
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'customer-area-core')
		BEGIN
			INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
			(N'customer-area-core', 1, 'Aruba', null, null, N'POST', N'https://my.aruba.it/sso?loginRedirectUri=%loginRedirectUri%', null,null, null, null)
		END
	ELSE
		BEGIN
			UPDATE [ArubaConfig].[dbo].[SSODestinationServices] SET 
				DestinationUrl= N'https://my.aruba.it/sso?loginRedirectUri=%loginRedirectUri%'
			WHERE ServiceName='customer-area-core'
		END	
END
BEGIN
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'customer-area-core-login-page')
		BEGIN
			INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
			(N'customer-area-core-login-page', 1, 'Aruba', null, null, N'GET', N'https://my.aruba.it?loginRedirectUri=%loginRedirectUri%', null,null, null, null)
		END
	ELSE
		BEGIN
			UPDATE [ArubaConfig].[dbo].[SSODestinationServices] SET 
				DestinationUrl= N'https://my.aruba.it?loginRedirectUri=%loginRedirectUri%'
			WHERE ServiceName='customer-area-core-login-page'
		END	
END
