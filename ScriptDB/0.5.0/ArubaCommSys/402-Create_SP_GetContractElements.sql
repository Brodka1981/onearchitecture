SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractElements')
    DROP PROCEDURE dbo.[GetContractElements]
GO

CREATE PROCEDURE [dbo].[GetContractElements]
	@ContractCode varchar(64)
AS
BEGIN
	SELECT 
		CAST((CASE WHEN [ParentContractElementID] IS NULL THEN 1 ELSE 0 END) AS BIT) AS IsRoot,
		CE.[StatusID],
		CE.[ActivatedOnUtc],
		CE.[ExpiresOnUtc],
		CE.[DeactivatedOnUtc],
		CE.[Description],
		p.[ProductCode],
		p.[Name],
		ce.Quantity,
		STUFF((SELECT ',' + CAST(ServiceID AS VARCHAR(10)) FROM [dbo].[COMM_ContractElementsServices] AS CES WHERE CES.[ContractElementID] = CE.[ContractElementID] 
		FOR XML PATH('')), 1, 1, '') AS ServiceIDs
	FROM 
		[dbo].[COMM_ContractElements] AS CE
		inner join [dbo].COMM_Contracts C on C.ContractID = CE.ContractID
		inner join [dbo].COMM_Products p on CE.ProductID=p.ProductID
	WHERE
		C.ContractCode = @ContractCode
END




GO
COMMIT
GO
