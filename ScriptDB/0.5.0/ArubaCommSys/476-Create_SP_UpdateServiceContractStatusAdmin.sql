SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateServiceContractStatusAdmin')
    DROP PROCEDURE dbo.[UpdateServiceContractStatusAdmin]
GO

CREATE PROCEDURE [dbo].[UpdateServiceContractStatusAdmin]
	@CompanyCode varchar(64),
	@ContractCode varchar(64),
	@ContractStatusID int, 
	@IsProcessing bit
AS

BEGIN
	SET NOCOUNT ON
	
	declare @CompanyID int
	declare @ContractID int

	SELECT	@CompanyID = SubjectID FROM CUST_Subjects 
	WHERE	SubjectCode = @CompanyCode	
	
	SELECT	@ContractID = ContractId FROM COMM_Contracts
	WHERE	ContractCode = @ContractCode and SupplierSubjectID = @CompanyID
	
	exec HistoricizeContract @ContractID
	
	UPDATE [ArubaCommSys].[dbo].[COMM_Contracts]
	   SET [StatusID] = @ContractStatusID, 
		   [IsProcessing] = @IsProcessing
	 WHERE ContractID = @ContractID

END


GO
COMMIT
GO