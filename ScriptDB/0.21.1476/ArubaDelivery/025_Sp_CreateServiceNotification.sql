USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE type = 'P' AND name = 'CreateServiceNotification')
    DROP PROCEDURE dbo.CreateServiceNotification
GO

CREATE PROCEDURE dbo.CreateServiceNotification
(
	@ServiceId INT,
	@ServiceNotificationTypeId INT,
	@NotificationKey VARCHAR(200),
	@ServiceNotificationStatusId INT,
	@SentAtUtc DATETIME,
	@SendErrorMessage VARCHAR(MAX) = NULL
)
AS
BEGIN

	INSERT INTO ServiceNotifications (ServiceId, ServiceNotificationTypeId, NotificationKey, ServiceNotificationStatusId, SentAtUtc, SendErrorMessage)
	VALUES (@ServiceId, @ServiceNotificationTypeId, @NotificationKey, @ServiceNotificationStatusId, @SentAtUtc, @SendErrorMessage)

	DECLARE @ServiceNotificationId INT;
	SET @ServiceNotificationId = SCOPE_IDENTITY();
	SELECT @ServiceNotificationId AS ServiceNotificationId

END
GO
