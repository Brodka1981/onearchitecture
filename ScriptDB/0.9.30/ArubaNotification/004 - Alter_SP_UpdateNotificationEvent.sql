SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateNotificationEvent')
	DROP PROCEDURE dbo.UpdateNotificationEvent
GO

CREATE PROCEDURE [dbo].[UpdateNotificationEvent]
	@NotificationEventID int,
	@NotificationID int,
	@CompanyID int,
	@CustomerID int,
	@NotifiedOnUtc datetime,
	@IsRead bit,
	@IsExpired bit,
	@OrderID int,
	@ServiceID int,
	@ModifiedBy varchar(64),
	@ModifiedOnUtc datetime
AS
BEGIN

	UPDATE [dbo].[NotificationEvent]
	SET    [NotificationID]=@NotificationID,
		   [CompanyID]=@CompanyID,
		   [CustomerID]=@CustomerID,
		   [NotifiedOnUtc]=@NotifiedOnUtc,
		   [IsRead]=@IsRead,
		   [IsExpired]=@IsExpired,
		   [OrderID]=@OrderID,	   
		   [OrderCode]=CAST (@OrderID AS VARCHAR(100)),
		   [ServiceID]=@ServiceID,
		   [ModifiedBy]=@ModifiedBy,
		   [ModifiedOnUtc]=@ModifiedOnUtc	
	WHERE [NotificationEventID]=@NotificationEventID
END
GO

COMMIT