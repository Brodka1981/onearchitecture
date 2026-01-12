SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderElementsProvisioningPar')
    DROP PROCEDURE dbo.[GetOrderElementsProvisioningPar]
GO


CREATE procedure [dbo].[GetOrderElementsProvisioningPar]	
    @OrderCode varchar(64),
    @ElementNumber int
as
Begin
		
	select ProvisioningTypeID,ParameterName,ParameterValue
	  from COMM_OrderElementProvisioningParameters p inner join comm_orders o on o.orderid=p.orderid
	 where OrderCode = @OrderCode
	   and ElementNumber = @ElementNumber
		  
end





GO
COMMIT
GO
