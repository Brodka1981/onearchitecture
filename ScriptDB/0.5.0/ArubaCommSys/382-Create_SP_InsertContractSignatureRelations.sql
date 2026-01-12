SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertContractSignatureRelations')
    DROP PROCEDURE dbo.[InsertContractSignatureRelations]
GO

CREATE PROCEDURE InsertContractSignatureRelations
	-- Add the parameters for the stored procedure here
	@ContractSignatureID int, 
	@ProductContractID int = null,
	@OperationContractID int = null
AS
BEGIN
INSERT INTO [dbo].[LEGL_ContractSignatureRelations]
           ([ContractSignatureID]
           ,[ProductContractID]
           ,[OperationContractID])
     VALUES
           (@ContractSignatureID,
           @ProductContractID,
           @OperationContractID)

END

GO
COMMIT
GO
