SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'GetServiceProvisioningStatusFromOrderId')
	DROP PROCEDURE [dbo].[GetServiceProvisioningStatusFromOrderId]
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE TYPE = 'P' AND NAME = 'GetServiceProvisioningStatus')
	DROP PROCEDURE [dbo].[GetServiceProvisioningStatus]
GO

CREATE PROCEDURE [dbo].[GetServiceProvisioningStatus]
(
	@OrderId INT,
    @ServiceId INT = NULL
)
AS
BEGIN

	  SELECT   OrderId
             , ServiceId
             , CASE WHEN Success = NULL THEN 0 ELSE 1 END     AS Success
             , COUNT(*)										  AS ServiceCount
             , SUM(CASE WHEN Processed = 1 THEN 1 ELSE 0 END) AS Processed
             , SUM(CASE WHEN Processed = 1 THEN 0 ELSE 1 END) AS NotProcessed             
         FROM  ServiceOrdersToProcess 
        WHERE  OrderId = @OrderId  
          AND  ( @ServiceId IS NULL OR ServiceId = @ServiceId ) 
        GROUP BY OrderId, ServiceId, Success

END
GO

COMMIT TRAN
GO
