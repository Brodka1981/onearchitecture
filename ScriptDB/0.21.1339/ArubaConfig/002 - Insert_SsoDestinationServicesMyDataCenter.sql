USE ArubaConfig
GO

BEGIN
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacentermodulerenew')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacentermodulerenew', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDatacenterRenewUpgrade&authToken=%SsoToken%&renewInfo=%RenewInfo%', null,null, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacentermoduleadd')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacentermoduleadd', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDataCenter', null,null, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacenterhousing')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacenterhousing', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDataCenterHousing', null,null, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacentermodulefastrenew')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacentermodulefastrenew', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDatacenterFastRenew&authToken=%SsoToken%&renewInfo=%RenewInfo%', null,null, null, null)
	END

	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacenterrenewupgradesd')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacenterrenewupgradesd', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDatacenterRenewUpgradeSD&authToken=%SsoToken%&renewInfo=%RenewInfo%', null,null, null, null)
	END
	
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationServices]
		WHERE ServiceName = 'mydatacenterhousingrenewupgrade')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationServices] VALUES
		(N'mydatacenterhousingrenewupgrade', 1, 'Aruba', null, null, N'POST', N'https://cart.aruba.it/SSO/Request?areaName=OneCart.MyDatacenter&workflowName=MyDatacenterHousingRenewUpgrade&authToken=%SsoToken%&renewInfo=%RenewInfo%', null,null, null, null)
	END
END