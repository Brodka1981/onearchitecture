SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUnPaidOrders')
    DROP PROCEDURE dbo.[GetUnPaidOrders]
GO


CREATE PROCEDURE [dbo].[GetUnPaidOrders]
	 @BrandID int
	,@UnpaidDays int = null

AS
BEGIN
	
	SELECT ordercode	       
	
	FROM COMM_Orders 
	
	WHERE 

	COMM_Orders.StatusID = 1 AND
	COMM_Orders.BillingStatusID = 1 AND
	SellerBrandID = @BrandID AND 
	datediff(day, CreatedOnUtc,getdate())> @UnpaidDays
		
END





GO
COMMIT
GO
