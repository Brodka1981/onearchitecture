USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeServiceStatus]    Script Date: 03/02/2017 16:42:41 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].[ChangeServiceStatus]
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
	ServiceDeliveryOnUtc = (case @ServiceStatusID when  2 then @OnUtc when 6 then @OnUtc else null end),
	ModifiedOnUtc = GETUTCDATE()
	where ServiceID = @ServiceID
END

GO


