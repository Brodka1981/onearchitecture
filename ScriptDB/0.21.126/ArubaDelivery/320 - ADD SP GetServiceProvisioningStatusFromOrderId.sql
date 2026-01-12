SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetServiceProvisioningStatusFromOrderId') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].[GetServiceProvisioningStatusFromOrderId]
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetServiceProvisioningStatusFromOrderId]
(
	@OrderId INT
)
AS
BEGIN

  	SELECT   @OrderID										AS OrderId
		   , COUNT(*)										AS ServiceCount
	       , SUM(CASE WHEN Processed = 1 THEN 1 ELSE 0 END) AS Processed
		   , SUM(CASE WHEN Processed = 1 THEN 0 ELSE 1 END) AS NotProcessed
	 FROM    ServiceOrdersToProcess 
	WHERE	 OrderId = @OrderId

END
GO

COMMIT TRAN