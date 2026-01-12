SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderElementProvisioningParametersByContractID')
    DROP PROCEDURE dbo.[GetOrderElementProvisioningParametersByContractID]
GO

CREATE PROCEDURE [dbo].[GetOrderElementProvisioningParametersByContractID]
	@ContractIDs VARCHAR(MAX)
AS
BEGIN
	SET @ContractIDs = ',' + @ContractIDs + ','
	SELECT
		O.ContractElementID,
		C.ContractID,
		O.ProductID,
		P.ProvisioningTypeID,
		P.ParameterName,
		P.ParameterValue,
		C.Quantity,
		C.ActivatedOnUtc,
		C.ExpiresOnUtc,
		C.DeactivatedOnUtc,
		N.CustomerSubjectID CustomerID,
		N.SupplierSubjectID CompanyID
	FROM [dbo].[COMM_OrderElementProvisioningParameters] AS P
		INNER JOIN [dbo].[COMM_OrderElements] AS O ON P.OrderID = O.OrderID AND P.ElementNumber = O.ElementNumber
		INNER JOIN [dbo].[COMM_ContractElements] AS C ON O.ContractElementID = C.ContractElementID
		INNER JOIN [dbo].[COMM_Contracts] AS N ON C.ContractID = N.ContractID
	WHERE
		CHARINDEX(',' + CAST(O.ContractID AS VARCHAR(10)) + ',', @ContractIDs) > 0
END




GO
COMMIT
GO
