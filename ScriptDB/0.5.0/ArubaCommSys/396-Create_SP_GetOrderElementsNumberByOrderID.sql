SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderElementsNumberByOrderID')
    DROP PROCEDURE dbo.[GetOrderElementsNumberByOrderID]
GO


CREATE PROCEDURE [dbo].[GetOrderElementsNumberByOrderID]
	@OrderCode varchar(64)
	
AS
BEGIN

	SELECT oe.ElementNumber, oe.ParentElementNumber
	FROM [dbo].[COMM_OrderElements] oe inner join COMM_Orders o on o.OrderId = oe.OrderId
	WHERE o.OrderCode = @OrderCode

END





GO
COMMIT
GO
