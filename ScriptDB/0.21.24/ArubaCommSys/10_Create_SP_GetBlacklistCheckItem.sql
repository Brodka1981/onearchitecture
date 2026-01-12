USE [ArubaCommSys]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetBlacklistCheckItem')
	DROP PROCEDURE [dbo].[GetBlacklistCheckItem]
GO

CREATE PROCEDURE [dbo].[GetBlacklistCheckItem]
	@Item nvarchar(255),
	@ItemTypeID int
AS
BEGIN
	IF EXISTS (
		SELECT ItemID FROM CUST_BlackListItems blis 
		WHERE blis.Item = @Item AND blis.ItemTypeID = @ItemTypeID
		AND blis.StatusID = 1 /* Enabled */
	)
	BEGIN
	    SELECT CAST(1 AS bit) AS ItemExist;
	END
	ELSE
	BEGIN
	   SELECT CAST(0 AS bit) AS ItemExist;
	END
END
GO

COMMIT TRAN
