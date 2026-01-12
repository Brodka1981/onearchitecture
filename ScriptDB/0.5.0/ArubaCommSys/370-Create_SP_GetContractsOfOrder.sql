SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetContractsOfOrder')
    DROP PROCEDURE dbo.[GetContractsOfOrder]
GO


CREATE procedure [dbo].[GetContractsOfOrder]	        
	@OrderCode varchar(64)
AS	
Begin	
	
	select ContractID
	  from COMM_ContractsOrders c inner join COMM_Orders o on o.OrderId = c.OrderId
	 where OrderCode = @OrderCode

end





GO
COMMIT
GO
