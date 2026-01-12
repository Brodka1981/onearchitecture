SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetRemainingPaymentForOrder')
    DROP PROCEDURE dbo.[GetRemainingPaymentForOrder]
GO


CREATE PROCEDURE [dbo].[GetRemainingPaymentForOrder]

@OrderCode varchar(64),
@RemainingPayment money output

AS
BEGIN
declare @PrevActualAmt decimal(18,2)
declare @OrderTotal decimal(18,2)

declare @OrderID int
select @OrderID = OrderId from COMM_Orders where OrderCode = @OrderCode

select @PrevActualAmt = sum(amount +[ActiveRebate] -[PassiveRebate]) --as PreviousActualAmount
from COMM_PaymentOrders
where [OrderID] = @OrderID

select @OrderTotal = [TotalPriceWithVat]
from [dbo].[COMM_Orders]
where [OrderID] = @OrderID


set @RemainingPayment = isnull(@OrderTotal,0) - isnull(@PrevActualAmt,0)

END




GO
COMMIT
GO
