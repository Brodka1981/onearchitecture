SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateOrderPaymentStatus')
    DROP PROCEDURE dbo.[UpdateOrderPaymentStatus]
GO


CREATE PROCEDURE [dbo].[UpdateOrderPaymentStatus]
	 @OrderCode varchar(64)
	,@OrderPaymentStatus varchar(50)
	,@Result int out 
AS
BEGIN
	
	SET NOCOUNT ON;

	Declare @OrderPaymentStatusID int
	Declare @TotalPaymentAmount int
	Declare @TotalOrderAmount int

	declare @OrderID int
	select @OrderID = OrderId from COMM_Orders where OrderCode = @OrderCode


	Set @Result = 0

	Select @OrderPaymentStatusID = OrderPaymentStatusID
	From [dbo].[COMM_OrderPaymentStatus]
	Where [Description] = @OrderPaymentStatus


	--Check if total amount related to Order > = Order total

	Select @TotalPaymentAmount = sum(amount + ActiveRebate - PassiveRebate)
	From [dbo].[COMM_PaymentOrders]
	where [OrderID] = @OrderID

	Select @TotalOrderAmount =[TotalPriceWithVat]
	from [dbo].[COMM_Orders]
	where [OrderID] = @OrderID
	
	if @TotalPaymentAmount > = @TotalOrderAmount	
	Begin
		Update [dbo].[COMM_Orders]
		set [OrderPaymentStatusID] = @OrderPaymentStatusID
		where [OrderID] = @OrderID

		if @@ROWCOUNT > 0 Begin
			set @Result = 1
		end
	End	
	
	
    
END




GO
COMMIT
GO
