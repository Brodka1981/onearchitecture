use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateServiceItem')
	DROP PROCEDURE dbo.[CreateServiceItem]
GO


CREATE PROCEDURE [dbo].[CreateServiceItem]
	@ServiceID INT,
	@ItemID INT
	
AS
BEGIN

	INSERT INTO [dbo].[ServiceItem] (ServiceID,ItemID,Processed)
	VALUES (@ServiceID, @ItemID,0)

END