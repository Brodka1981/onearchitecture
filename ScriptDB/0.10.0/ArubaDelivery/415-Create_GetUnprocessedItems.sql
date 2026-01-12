use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetUnprocessedItems')
	DROP PROCEDURE dbo.[GetUnprocessedItems]
GO


CREATE PROCEDURE [dbo].[GetUnprocessedItems]
	@ServiceID INT
	
AS
BEGIN

	Select ItemID
	From ServiceItem
	where ServiceID = @ServiceID And Processed = 0

END