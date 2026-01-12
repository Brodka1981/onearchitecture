SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetDeliveryDataSnapshot')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetDeliveryDataSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetDeliveryDataSnapshot]
	@CurrentPage INT,
	@PageSize INT
AS
BEGIN

	SELECT [dd].[ID],
		   [dd].[NotificationEventID],
		   [dd].[StatusID],
		   [dd].[ChannelID],
		   [dd].[Recipient],
		   [dd].[Sender],
		   [dd].[CreatedOnUtc],
		   [dd].[ModifiedOnUtc],
		   [dd].[IsCopy],
		   [dd].[LanguageID],
		   [dd].[Title],
		   [dd].[Content],
		   [ne].[OrderID],
		   [ne].[ServiceID]
	  FROM [DeliverData] dd INNER JOIN DeliveryDataSnapshot dds ON (dd.ID = dds.ID)	
			INNER JOIN [NotificationEvent] ne ON ([dd].[NotificationEventID] = [ne].[NotificationEventID])
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))

END
GO

COMMIT TRAN
