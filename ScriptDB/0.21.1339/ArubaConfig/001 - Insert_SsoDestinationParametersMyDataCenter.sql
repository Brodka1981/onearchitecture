USE ArubaConfig
GO

BEGIN
	--MyDataCenterModule Renew
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacentermodulerenew' AND ParameterName = 'RenewInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacentermodulerenew', 1, N'Aruba', null, null, N'RenewInfo', N'%renewInfo%', null)
	END

	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacentermodulerenew' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacentermodulerenew', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END

	--MyDataCenterModule Add
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacentermoduleadd' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacentermoduleadd', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END
	
	--MyDataCenterHosing Add
	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacenterhousing' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacenterhousing', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END
	
	--MyDataCenterModule FastRenew
		IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacentermodulefastrenew' AND ParameterName = 'RenewInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacentermodulefastrenew', 1, N'Aruba', null, null, N'RenewInfo', N'%renewInfo%', null)
	END

	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacentermodulefastrenew' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacentermodulefastrenew', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END

	--MyDatacenterRenewUpgradeSD
		IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacenterrenewupgradesd' AND ParameterName = 'RenewInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacenterrenewupgradesd', 1, N'Aruba', null, null, N'RenewInfo', N'%renewInfo%', null)
	END

	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacenterrenewupgradesd' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacenterrenewupgradesd', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END
	
	--MyDatacenterHousingRenewUpgrade
		IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacenterhousingrenewupgrade' AND ParameterName = 'RenewInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacenterhousingrenewupgrade', 1, N'Aruba', null, null, N'RenewInfo', N'%renewInfo%', null)
	END

	IF NOT EXISTS (SELECT * FROM [ArubaConfig].[dbo].[SSODestinationParameters]
		WHERE ServiceName = 'mydatacenterhousingrenewupgrade' AND ParameterName = 'AuthenticationInfo')
	BEGIN
		INSERT INTO [ArubaConfig].[dbo].[SSODestinationParameters] VALUES
		(N'mydatacenterhousingrenewupgrade', 1, N'Aruba', null, null, N'AuthenticationInfo', N'%authenticationInfo%', null)
	END
	
	
	
	
END