SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeServiceStatus')
	DROP PROCEDURE dbo.ChangeServiceStatus
GO

CREATE PROCEDURE ChangeServiceStatus
	@ServiceID INT,
	@ServiceStatusID INT,
	@ExpiresOnUtc datetime,
	@ServiceDeliveryMessage varchar(max) = null,
	@OnUtc datetime,
	@By varchar(128)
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
           ,@By
           ,OrderID
           ,ServiceDeliveryMessage
           ,ServiceDeliveryOnUtc
           ,SuspendedOnUtc
           ,ServiceDeliveryStatusID FROM Services WHERE ServiceID = @ServiceID

	UPDATE Services
	set ExpiresOnUtc = (case @ServiceStatusID when  2 then @ExpiresOnUtc else ExpiresOnUtc end),
	ActivatedOnUtc = (case @ServiceStatusID when  2 then @OnUtc else ActivatedOnUtc end),
	DeactivatedOnUtc = (case @ServiceStatusID when  6 then @OnUtc else DeactivatedOnUtc end),	
	ServiceStatusID = @ServiceStatusID,
	ServiceDeliveryMessage = @ServiceDeliveryMessage,
	ServiceDeliveryStatusID = (case @ServiceStatusID when  2 then 1 when 6 then 1 else null end),
	ServiceDeliveryOnUtc = (case @ServiceStatusID when  2 then @OnUtc when 6 then @OnUtc else null end)
	where ServiceID = @ServiceID
END
GO

COMMIT
GO