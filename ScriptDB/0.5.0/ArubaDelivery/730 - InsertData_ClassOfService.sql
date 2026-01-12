SET XACT_ABORT ON
BEGIN TRAN

IF NOT EXISTS (SELECT * FROM [dbo].[ClassesOfService] WHERE ClassOfServiceID = 2 AND ProvisioningTypeID = 2)
	INSERT INTO [dbo].[ClassesOfService] VALUES (2, 2, 'Widnows WebHosting - Basic')
IF NOT EXISTS (SELECT * FROM [dbo].[ClassesOfService] WHERE ClassOfServiceID = 3 AND ProvisioningTypeID = 2)
	INSERT INTO [dbo].[ClassesOfService] VALUES (3, 2, 'Widnows WebHosting - Professional')
IF NOT EXISTS (SELECT * FROM [dbo].[ClassesOfService] WHERE ClassOfServiceID = 4 AND ProvisioningTypeID = 2)
	INSERT INTO [dbo].[ClassesOfService] VALUES (4, 2, 'Linux WebHosting - Basic')
IF NOT EXISTS (SELECT * FROM [dbo].[ClassesOfService] WHERE ClassOfServiceID = 5 AND ProvisioningTypeID = 2)
	INSERT INTO [dbo].[ClassesOfService] VALUES (5, 2, 'Linux WebHosting - Professional')
	
DECLARE @parameterTypeID INT = 5
INSERT INTO	[dbo].[ParameterTypes] VALUES (@parameterTypeID, 'string')
INSERT INTO	[dbo].[ProvisioningParameters] VALUES (2, 'ClassOfService', @parameterTypeID, 0, 'U', 0)

COMMIT