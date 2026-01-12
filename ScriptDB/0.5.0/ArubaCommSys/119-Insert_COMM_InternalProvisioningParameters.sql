/*SET XACT_ABORT ON
BEGIN TRAN

DECLARE @ParameterName nvarchar(50) = 'ClassOfService'

IF NOT EXISTS (SELECT * FROM [dbo].[COMM_InternalProvisioningParameters] ipp JOIN [dbo].[COMM_Products] p ON p.[ProductID] = ipp.[ProductID] WHERE p.[ProductCode] = 'WS-HOST-BASIC-WIN')
	INSERT INTO [dbo].[COMM_InternalProvisioningParameters]
		VALUES ((SELECT PrevisioningTypeID FROM [dbo].[COMM_Products] p
					JOIN [dbo].[COMM_ProductsPrevisioningTypes] ppt ON p.[ProductID] = ppt.[ProductID]
					WHERE [ProductCode] = 'WS-HOST-BASIC-WIN'), 
				@ParameterName, 2, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-HOST-BASIC-WIN'))
	
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_InternalProvisioningParameters] ipp JOIN [dbo].[COMM_Products] p ON p.[ProductID] = ipp.[ProductID] WHERE p.[ProductCode] = 'WS-HOST-PRO-WIN')
	INSERT INTO [dbo].[COMM_InternalProvisioningParameters]
		VALUES ((SELECT PrevisioningTypeID FROM [dbo].[COMM_Products] p
					JOIN [dbo].[COMM_ProductsPrevisioningTypes] ppt ON p.[ProductID] = ppt.[ProductID]
					WHERE [ProductCode] = 'WS-HOST-PRO-WIN'), 
				@ParameterName, 3, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-HOST-PRO-WIN'))
	
IF NOT EXISTS (SELECT * FROM [dbo].[COMM_InternalProvisioningParameters] ipp JOIN [dbo].[COMM_Products] p ON p.[ProductID] = ipp.[ProductID] WHERE p.[ProductCode] = 'WS-HOST-BASIC-LNX')
	INSERT INTO [dbo].[COMM_InternalProvisioningParameters]
		VALUES ((SELECT PrevisioningTypeID FROM [dbo].[COMM_Products] p
					JOIN [dbo].[COMM_ProductsPrevisioningTypes] ppt ON p.[ProductID] = ppt.[ProductID]
					WHERE [ProductCode] = 'WS-HOST-BASIC-LNX'), 
				@ParameterName, 4, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-HOST-BASIC-LNX'))

IF NOT EXISTS (SELECT * FROM [dbo].[COMM_InternalProvisioningParameters] ipp JOIN [dbo].[COMM_Products] p ON p.[ProductID] = ipp.[ProductID] WHERE p.[ProductCode] = 'WS-HOST-PRO-LNX')
	INSERT INTO [dbo].[COMM_InternalProvisioningParameters]
		VALUES ((SELECT PrevisioningTypeID FROM [dbo].[COMM_Products] p
					JOIN [dbo].[COMM_ProductsPrevisioningTypes] ppt ON p.[ProductID] = ppt.[ProductID]
					WHERE [ProductCode] = 'WS-HOST-PRO-LNX'), 
				@ParameterName, 5, (SELECT ProductID FROM [dbo].[COMM_Products] WHERE [ProductCode] = 'WS-HOST-PRO-LNX'))

COMMIT

*/