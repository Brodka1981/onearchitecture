SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'GetOrderToProcessIdFromServiceId')
	DROP PROCEDURE [dbo].[GetOrderToProcessIdFromServiceId]
GO

CREATE PROCEDURE [dbo].[GetOrderToProcessIdFromServiceId]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	/*SELECT OrderID 
	  FROM ServiceOrdersToProcess -- TODO: Should this be [Services]?
	 WHERE ServiceId = @serviceId
	 */
	SELECT sotp.OrderID 
	  FROM ServiceOrdersToProcess sotp left join Services s
	  on (sotp.ServiceId = s.ServiceID and sotp.OrderId = s.OrderID)
	 WHERE sotp.ServiceId = @serviceId
	 order by s.OrderID desc, sotp.OrderID desc
	 
END
GO

COMMIT TRAN
GO
