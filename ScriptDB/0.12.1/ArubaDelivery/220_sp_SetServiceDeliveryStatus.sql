SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetServiceDeliveryStatus')
	DROP PROCEDURE SetServiceDeliveryStatus
GO

CREATE PROCEDURE SetServiceDeliveryStatus
	@ServiceID INT,
	@ServiceDeliveryID int,
	@ServiceDeliveryMessage varchar(max),
	@OnUtc datetime
AS
BEGIN

	INSERT INTO ServicesHistory
           (ServiceID
           ,ParentServiceID
           ,CompanyID
           ,CustomerID
           ,ProvisioningTypeID
           ,ActivatedOnUtc
           ,ExpiresOnUtc
           ,DeactivatedOnUtc
           ,ClassOfServiceID
           ,Quantity
           ,ServiceStatusID
           ,HistoryOnUtc
           ,HistoryBy
           ,OrderID
           ,ServiceDeliveryMessage
           ,ServiceDeliveryOnUtc
           ,SuspendedOnUtc
           ,ServiceDeliveryStatusID)
     SELECT ServiceID
           ,ParentServiceID
           ,CompanyID
           ,CustomerID
           ,ProvisioningTypeID
           ,ActivatedOnUtc
           ,ExpiresOnUtc
           ,DeactivatedOnUtc
           ,ClassOfServiceID
           ,Quantity
           ,ServiceStatusID
           ,@OnUtc
           ,'System'
           ,OrderID
           ,ServiceDeliveryMessage
           ,ServiceDeliveryOnUtc
           ,SuspendedOnUtc
           ,ServiceDeliveryStatusID FROM Services WHERE ServiceID = @ServiceID

	UPDATE Services
	SET ServiceDeliveryStatusID = @ServiceDeliveryID,
	ServiceDeliveryMessage = @ServiceDeliveryMessage,
	ServiceDeliveryOnUtc = @OnUtc
	WHERE ServiceID = @ServiceID
END

GO
COMMIT