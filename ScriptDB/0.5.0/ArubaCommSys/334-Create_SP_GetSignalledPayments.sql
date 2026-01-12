SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSignalledPayments')
    DROP PROCEDURE dbo.[GetSignalledPayments]
GO


CREATE procedure [dbo].[GetSignalledPayments] 
 @OrderCode varchar(64) = NULL,
 @ShopCode varchar(50) = NULL,
 @AuthorizationCode varchar(50) = NULL

AS
BEGIN
	SELECT PAY.*
	  FROM dbo.COMM_Orders as ORD inner join dbo.COMM_SignalledPayments as PAY ON ORD.OrderID = PAY.OrderID
	  where 
		(@OrderCode IS NULL OR ORD.OrderCode = @OrderCode)
		AND (@ShopCode IS NULL OR PAY.ShopCode = @ShopCode)
		AND (@AuthorizationCode IS NULL OR PAY.AuthorizationCode = @AuthorizationCode)
		
END			



GO
COMMIT
GO
