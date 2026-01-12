use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetMaxProcessedItemID')
	DROP PROCEDURE dbo.[GetMaxProcessedItemID]
GO


CREATE PROCEDURE [dbo].[GetMaxProcessedItemID]

AS
BEGIN

	Select MAX(ItemID)
	from ServiceItem

END