SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_RemoveDeliveryDataFromSnapshot')
	DROP PROCEDURE [dbo].[USP_Infrastructure_RemoveDeliveryDataFromSnapshot]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_RemoveDeliveryDataFromSnapshot]
	@CurrentPage INT,
	@PageSize INT
AS
BEGIN
	DECLARE @IDsToRemove 
		AS TABLE(ID uniqueidentifier, ToDelete BIT);

	INSERT INTO @IDsToRemove(ID, ToDelete)
	SELECT ID, ToDelete
	  FROM DeliveryDataSnapshot
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))

	BEGIN TRAN;
	BEGIN TRY
		DELETE FROM DeliveryDataSnapshot WHERE ID in (SELECT ID FROM @IDsToRemove)
		DELETE FROM DeliverData WHERE ID in (SELECT ID FROM @IDsToRemove WHERE ToDelete = 1)
		COMMIT TRAN;
	END TRY
	BEGIN CATCH
		ROLLBACK TRAN;
	END CATCH
END
GO

COMMIT TRAN
