use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetItemByID')
	DROP PROCEDURE dbo.[GetItemByID]
GO


CREATE PROCEDURE [dbo].[GetItemByID]
	@ServiceID INT,
	@ItemID INT
	
AS
BEGIN

	Select *
	from ServiceItem
	where ServiceID = @ServiceID
	AND ItemID = @ItemID

END