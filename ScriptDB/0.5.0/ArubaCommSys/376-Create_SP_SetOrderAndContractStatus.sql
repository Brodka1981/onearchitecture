SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetOrderAndContractStatus')
    DROP PROCEDURE dbo.[SetOrderAndContractStatus]
GO


CREATE PROCEDURE [dbo].[SetOrderAndContractStatus]
	@OrderCode varchar(64),
	@ContractID int,
	@OrderStatus int,
	@ContractStatus int,
	@HitoricizeContract bit = 0
AS
BEGIN

	IF @OrderStatus IS NOT NULL
	BEGIN
		UPDATE [dbo].[COMM_Orders]
		SET StatusID = @OrderStatus
		WHERE OrderCode = @OrderCode
	END
	
	IF @ContractStatus IS NOT NULL
	BEGIN
		
		if(@HitoricizeContract = 1)
		begin
			-- copy the contract in history tables and increment Version number
			EXEC HistoricizeContract @ContractID
		end

		UPDATE [dbo].[COMM_Contracts]
		SET StatusID = @ContractStatus
		WHERE ContractID = @ContractID
	END

END


GO
COMMIT
GO
