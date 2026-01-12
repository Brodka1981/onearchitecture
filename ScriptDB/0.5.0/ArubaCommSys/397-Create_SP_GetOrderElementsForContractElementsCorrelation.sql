SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderElementsForContractElementsCorrelation')
    DROP PROCEDURE dbo.[GetOrderElementsForContractElementsCorrelation]
GO

CREATE PROCEDURE [dbo].[GetOrderElementsForContractElementsCorrelation]
	@OrderID INT
AS
BEGIN
	SELECT OrderID, ElementNumber, ContractElementID
	FROM [dbo].[COMM_OrderElements]
	WHERE OrderID = @OrderID AND ParentElementNumber IS NOT NULL
END




GO
COMMIT
GO
