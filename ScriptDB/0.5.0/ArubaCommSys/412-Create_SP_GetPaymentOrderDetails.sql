SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPaymentOrderDetails')
    DROP PROCEDURE dbo.[GetPaymentOrderDetails]
GO


CREATE procedure [dbo].[GetPaymentOrderDetails]
( 
	@PaymentID int
)
AS
BEGIN
		SELECT 
		   o.OrderCode	
		  ,ops.[Description] as Stato
		  ,cat.ProductCategoryCode as TipoServizio
		  ,cat.name as DettaglioServizio		 		
		  ,o.[TotalPriceWithVat] as Amount				
		  ,o.[CreatedOnUtc] as OrderDate	
		  ,sub.UserName	    
		  ,PO.[Amount] as PaymentAmount
		  ,PO.[ActiveRebate] 
		  ,PO.[PassiveRebate]
		  ,o.[OrderPaymentStatusID]
		 
		FROM [dbo].[COMM_Orders] as o
			inner JOIN [dbo].[COMM_Currencies] cu ON cu.[CurrencyID] = o.[CurrencyID]  			
			INNER JOIN [dbo].[CUST_Subjects] as sub ON sub.[SubjectId]= o.[PurchaserSubjectID] and sub.SubjectTypeId= 4
			INNER JOIN [dbo].[CUST_SubjectIdentities] SI ON si.[SubjectId] = sub.subjectID and SI.SubjectIdentityTypeId = 1
			INNER JOIN [dbo].[COMM_Brands] as bra On sub.[ParentSubjectBrandId] = bra.BrandId
			LEFT JOIN [dbo].[COMM_ProductCategories] as cat ON cat.ProductCategoryID=o.MainCategoryID
			inner join [dbo].[COMM_OrderPaymentStatus] OPS on ops.OrderPaymentStatusID = o.OrderPaymentStatusID
			inner join [dbo].[COMM_PaymentOrders] PO on PO.[OrderID] = o.OrderID
			inner join [dbo].[COMM_Payments] P on p.PaymentID = PO.PaymentID
		WHERE p.PaymentID = @PaymentID

END
GO
COMMIT
GO
