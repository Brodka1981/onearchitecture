SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOrderToProcessIdFromServiceId')
	DROP PROCEDURE [dbo].[GetOrderToProcessIdFromServiceId]
GO

CREATE PROCEDURE [dbo].[GetOrderToProcessIdFromServiceId]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	SELECT OrderID 
	  FROM ServiceOrdersToProcess -- TODO: Should this be [Services]?
	 WHERE ServiceId = @serviceId

END
GO

COMMIT TRAN
