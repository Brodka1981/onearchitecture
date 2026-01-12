USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryDataDetails')
	DROP PROCEDURE [dbo].USP_Infrastructure_GetDeliveryDataDetails
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetDeliveryDataDetails]
	@DeliveryDataId uniqueidentifier
AS
BEGIN

	SELECT dd.ID, dd.NotificationEventID, dd.StatusID, dd.ChannelID, dd.LanguageID, dd.Recipient, 
			dd.Sender, dd.CreatedOnUtc, dd.ModifiedOnUtc, dd.IsCopy, dd.Title, dd.Content, ne.OrderID, ne.ServiceID
	  FROM DeliverData dd WITH(NOLOCK) JOIN NotificationEvent ne WITH(NOLOCK) ON (dd.NotificationEventID = ne.NotificationEventID)
	 WHERE ID = @DeliveryDataId

END
GO

COMMIT TRAN
