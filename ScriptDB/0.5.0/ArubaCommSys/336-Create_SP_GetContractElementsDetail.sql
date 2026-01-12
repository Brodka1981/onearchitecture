SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractElementsDetail')
    DROP PROCEDURE dbo.[GetContractElementsDetail]
GO

CREATE PROCEDURE [dbo].[GetContractElementsDetail]
	@ContractID INT
AS
BEGIN
	SELECT [ContractElementID]
      ,[ContractID]
      ,[StatusID]
      ,[ActivatedOnUtc]
      ,[ExpiresOnUtc]
      ,[DeactivatedOnUtc]
      ,[ProductID]
      ,[Quantity]
      ,[ParentContractElementID]
	  ,[Description]
	  ,(SELECT ProductVariantCode FROM COMM_ProductVariant WHERE ProductVariantID = CE.[ProductVariantID]) AS ProductVariantCode
	FROM 
		[dbo].[COMM_ContractElements] AS CE
	WHERE
		[ContractID] = @ContractID
END




GO
COMMIT
GO
