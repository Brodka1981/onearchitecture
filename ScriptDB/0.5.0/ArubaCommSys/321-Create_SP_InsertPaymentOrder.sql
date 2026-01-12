SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertPaymentOrder')
    DROP PROCEDURE dbo.[InsertPaymentOrder]
GO


CREATE PROCEDURE [dbo].[InsertPaymentOrder]
	 @OrderCode varchar(64)
	,@PaymentID int
	,@Amount decimal(18,2)
	,@ActiveRebate decimal(18,2)
	,@PassiveRebate decimal(18,2)
	,@PaymentOrderID int out

AS
BEGIN
	
declare @OrderID int
select @OrderID = OrderId from COMM_Orders where OrderCode = @OrderCode


INSERT INTO [dbo].[COMM_PaymentOrders]
           ([OrderID]
           ,[PaymentID]
           ,[Amount]
           ,[ActiveRebate]
           ,[PassiveRebate])
     VALUES
           (@OrderID
           ,@PaymentID
           ,@Amount
           ,@ActiveRebate
           ,@PassiveRebate)


select @PaymentOrderID = SCOPE_IDENTITY()

END




GO
COMMIT
GO
