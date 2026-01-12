use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetServiceItemAsProcessed')
	DROP PROCEDURE dbo.[SetServiceItemAsProcessed]
GO


CREATE PROCEDURE [dbo].[SetServiceItemAsProcessed]
	@ServiceID INT,
	@ItemID INT
	
AS
BEGIN

	update ServiceItem
	Set Processed = 1
	Where ServiceItem.ItemID = @ItemID AND ServiceItem.ServiceID = @ServiceID

END