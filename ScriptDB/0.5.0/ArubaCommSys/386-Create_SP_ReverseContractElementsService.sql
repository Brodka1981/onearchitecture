SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ReverseContractElementsService')
    DROP PROCEDURE dbo.[ReverseContractElementsService]
GO

CREATE PROCEDURE [dbo].[ReverseContractElementsService]
	@ContractElementID INT,	
	@ServiceID INT
AS
BEGIN
	DELETE FROM [dbo].[COMM_ContractElementsServices]
	WHERE ContractElementID = @ContractElementID AND ServiceID = @ServiceID
END




GO
COMMIT
GO
