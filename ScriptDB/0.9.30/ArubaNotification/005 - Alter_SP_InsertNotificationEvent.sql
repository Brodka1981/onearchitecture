SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotification]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEvent')
	DROP PROCEDURE dbo.InsertNotificationEvent
GO

CREATE PROCEDURE [dbo].[InsertNotificationEvent]
	@NotificationID int, 
	@CompanyID int = null, 
	@CustomerID int, 
	@NotifiedOnUtc datetime, 
	@IsRead bit, 
	@IsExpired bit, 
	@OrderID int = null, 	
	@ServiceID int = null, 
	@CreatedOnUtc datetime = null, 
	@CreatedBy varchar(64) = null
AS
BEGIN
	INSERT INTO [dbo].[NotificationEvent]
			(NotificationID, CompanyID, CustomerID, NotifiedOnUtc, IsRead, IsExpired, OrderID, OrderCode, ServiceID, CreatedOnUtc, CreatedBy)
	VALUES
		(@NotificationID, @CompanyID, @CustomerID, @NotifiedOnUtc, @IsRead, @IsExpired, @OrderID, CAST (@OrderID AS VARCHAR(100)), @ServiceID, @CreatedOnUtc, @CreatedBy)
	
	select CAST(SCOPE_IDENTITY() AS INT) as 'NotificationEventID'
END

GO

COMMIT