USE ArubaNotification
GO

/****** Object:  StoredProcedure [dbo].[USP_Infrastructure_GetDeliveryDataSnapshot]    Script Date: 18/01/2017 10:58:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE USP_Infrastructure_GetDeliveryDataSnapshot
	@CurrentPage INT,
	@PageSize INT
AS
BEGIN

		SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
		SELECT 
			dd.ID,
			dd.NotificationEventID,
			dd.StatusID,
			dd.ChannelID,
			dd.Recipient,
			dd.Sender,
			dd.CreatedOnUtc,
			dd.ModifiedOnUtc,
			dd.IsCopy,
			dd.LanguageID,
			dd.Title,
			dd.Content,
			ne.OrderID,
			ne.ServiceID,
			ni.ServiceTypeID
		FROM DeliverData dd
		INNER JOIN DeliveryDataSnapshot dds ON (dd.ID = dds.ID)	
		INNER JOIN NotificationEvent ne ON (dd.NotificationEventID = ne.NotificationEventID)
		INNER JOIN Notification ni ON (ne.NotificationID = ni.NotificationID)
		WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO
