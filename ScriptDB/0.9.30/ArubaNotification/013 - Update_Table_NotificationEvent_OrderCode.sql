SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

UPDATE NotificationEvent
SET OrderCode = CAST (OrderID AS VARCHAR(100))
WHERE OrderID is not null and OrderCode is null

GO

COMMIT