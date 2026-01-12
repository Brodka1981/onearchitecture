SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProductInternalProvisioningParametersByContractID')
    DROP PROCEDURE dbo.[GetProductInternalProvisioningParametersByContractID]
GO

CREATE PROCEDURE [dbo].[GetProductInternalProvisioningParametersByContractID]
	@ContractIDs VARCHAR(MAX)
AS
BEGIN
	SET @ContractIDs = ',' + @ContractIDs + ','
	SELECT
		P.[ProvisioningTypeID]
		,P.[ParameterName]
		,P.[ParameterValue]
		,P.[ProductID]
	FROM [dbo].[COMM_InternalProvisioningParameters] AS P
		INNER JOIN [dbo].[COMM_OrderElements] AS O ON P.[ProductID] = O.[ProductID]
	WHERE
		CHARINDEX(',' + CAST(O.ContractID AS VARCHAR(10)) + ',', @ContractIDs) > 0
END




GO
COMMIT
GO
