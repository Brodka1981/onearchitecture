SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateServiceContractElementStatusAdmin')
    DROP PROCEDURE dbo.[UpdateServiceContractElementStatusAdmin]
GO

CREATE PROCEDURE [dbo].[UpdateServiceContractElementStatusAdmin]
	@ContractElementID int, 
	@ContractElementStatusID int, 
	@IsProcessing bit
AS

BEGIN
	SET NOCOUNT ON
		
	UPDATE [ArubaCommSys].[dbo].[COMM_ContractElements]
	   SET [StatusID] = @ContractElementStatusID
		  ,[IsProcessing] = @IsProcessing
	 WHERE ContractElementID = @ContractElementID

END
GO
COMMIT
GO