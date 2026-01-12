USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure USP_InsertServicesHistory Script Date: 08/02/2017 15:08:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_InsertServicesHistory')
   EXEC('CREATE PROCEDURE USP_InsertServicesHistory AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE USP_InsertServicesHistory
	@ServiceID INT,
	@HistoryBy VARCHAR(50) = 'System'
AS
BEGIN

DECLARE @now DATETIME = GETUTCDATE()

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
			,OrderID
			,ServiceDeliveryMessage
			,ServiceDeliveryOnUtc
			,SuspendedOnUtc
			,ServiceDeliveryStatusID
			,LoginID
			,Login
			,DeletedOnUtc
			,CreatedOnUtc
			,ModifiedOnUtc

			,HistoryOnUtc
			,HistoryBy
			)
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
			,OrderID
			,ServiceDeliveryMessage
			,ServiceDeliveryOnUtc
			,SuspendedOnUtc
			,ServiceDeliveryStatusID 
			,LoginID
			,Login
			,DeletedOnUtc
			,CreatedOnUtc
			,ModifiedOnUtc

			,@now
			,@HistoryBy

			FROM Services 
			WHERE ServiceID = @ServiceID
	
END
