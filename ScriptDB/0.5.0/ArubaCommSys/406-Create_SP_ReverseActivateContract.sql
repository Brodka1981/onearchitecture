SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ReverseActivateContract')
    DROP PROCEDURE dbo.[ReverseActivateContract]
GO

CREATE PROCEDURE [dbo].[ReverseActivateContract]
	@ContractID int

AS
BEGIN

	DECLARE @OrderId int
	
	SET @OrderId = (SELECT OrderId FROM [dbo].[COMM_ContractsOrders] WHERE ContractID = @ContractID)

	DELETE FROM [dbo].[COMM_ContractElements] WHERE ContractID = @ContractID
	DELETE FROM [dbo].[COMM_ContractsOrders] WHERE ContractID = @ContractID
	DELETE FROM [dbo].[COMM_Contracts] WHERE ContractID = @ContractID

	UPDATE [dbo].[COMM_Orders] SET StatusID = 1 WHERE OrderId = @OrderId
	UPDATE [dbo].[COMM_OrderElements] SET [ContractID] = null, [ContractElementID] = null WHERE ContractID = @ContractID
END




GO
COMMIT
GO
