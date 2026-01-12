SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 1 and [ParameterName]='AuthCode')	
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (1, N'AuthCode', 2, 1, N'U', 0, 0, 0)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 1 and [ParameterName]='DomainName')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (1, N'DomainName', 1, 1, N'U', 1, 1, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 2 and [ParameterName]='ClassOfService')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (2, N'ClassOfService', 3, 0, N'U', 0, 0, 0)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 3 and [ParameterName]='URL')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (3, N'URL', 6, 1, N'U', 0, 0, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 4 and [ParameterName]='AuthoritativeDNS')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (4, N'AuthoritativeDNS', 5, 1, N'U', 0, 0, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 9 and [ParameterName]='ClassOfService')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (9, N'ClassOfService', 3, 0, N'U', 0, 0, 0)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 9 and [ParameterName]='DomainName')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (9, N'DomainName', 1, 1, N'U', 0, 0, 0)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 9 and [ParameterName]='PECMailboxName')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (9, N'PECMailboxName', 7, 1, N'U', 0, 0, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 10 and [ParameterName]='DomainName')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (10, N'DomainName', 1, 1, N'U', 0, 0, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 11 and [ParameterName]='DomainName')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (11, N'DomainName', 1, 1, N'U', 0, 0, 1)
	IF NOT EXISTS (SELECT * FROM [dbo].[ProvisioningParameters] WHERE [PrevisioningTypeID] = 14 and [ParameterName]='Host')
		INSERT [dbo].[ProvisioningParameters] ([PrevisioningTypeID], [ParameterName], [ParameterTypeID], [IsUserSpecified], [UoMID], [IsDescriptive], [CopyEverywhere], [IsMandatory]) 
		VALUES (14, N'Host', 4, 1, N'U', 0, 0, 1)

COMMIT
GO