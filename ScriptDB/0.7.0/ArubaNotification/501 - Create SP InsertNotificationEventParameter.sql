USE [ArubaNotification]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertNotificationEventParameter')
    DROP PROCEDURE dbo.[InsertNotificationEventParameter]
GO
CREATE PROCEDURE [dbo].[InsertNotificationEventParameter]
	@NotificationEventID int,
	@NotificationID int, 
	@ParameterName nvarchar(50), 
	@ParameterValue nvarchar(max), 
	@CreatedOnUtc datetime,
	@CreatedBy varchar(64),
	@ModifiedOnUtc datetime,
	@ModifiedBy varchar(64)	
AS
BEGIN

	INSERT INTO [dbo].[NotificationEventParameters]
		(NotificationEventID, NotificationID, ParameterName, ParameterValue, CreatedOnUtc, CreatedBy, ModifiedOnUtc, ModifiedBy)
	VALUES
		(@NotificationEventID, @NotificationID, @ParameterName, @ParameterValue, @CreatedOnUtc, @CreatedBy, @ModifiedOnUtc, @ModifiedBy)

END
