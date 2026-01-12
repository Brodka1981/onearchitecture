SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetContractIDAndContractElementIDInOrderElement')
    DROP PROCEDURE dbo.[SetContractIDAndContractElementIDInOrderElement]
GO


CREATE PROCEDURE [dbo].[SetContractIDAndContractElementIDInOrderElement]
	@OrderCode varchar(64),
	@ElementNumber INT,
	@ContractID INT,	
	@ContractElementID INT
AS
BEGIN
	UPDATE [dbo].[COMM_OrderElements]
	SET ContractID = @ContractID, ContractElementID = @ContractElementID
	from [COMM_OrderElements] inner join COMM_Orders on COMM_Orders.OrderId = [COMM_OrderElements].OrderId
	WHERE OrderCode = @OrderCode AND ElementNumber = @ElementNumber
END





GO
COMMIT
GO
