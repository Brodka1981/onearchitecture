SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteContractSignature')
    DROP PROCEDURE dbo.[DeleteContractSignature]
GO

Create PROCEDURE [dbo].[DeleteContractSignature]
	@ContractSignatureID int
AS
BEGIN

DELETE FROM [dbo].[LEGL_ContractSignatures]
WHERE [ContractSignatureID] = @ContractSignatureID 

END




GO
COMMIT
GO
