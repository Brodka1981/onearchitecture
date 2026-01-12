SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPaymentOrders')
    DROP PROCEDURE dbo.[GetPaymentOrders]
GO

CREATE procedure [dbo].[GetPaymentOrders]       
	@PaymentID int = null,
	@OrderCode varchar(64) = null		
AS
BEGIN

	Select 
	   [PaymentOrderID]
	  ,[OrderCode]
	  ,[PaymentID]
	  ,[Amount]
	  ,[ActiveRebate]
	  ,[PassiveRebate] 
	from [dbo].[COMM_PaymentOrders]
	inner join COMM_Orders o on o.OrderId = [COMM_PaymentOrders].OrderId
	where (@PaymentID is null or [PaymentID] = @PaymentID)
	and  (@OrderCode is null or  OrderCode = @OrderCode)
	
END





GO
COMMIT
GO
