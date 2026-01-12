SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'HistorizeService')
	DROP PROCEDURE dbo.HistorizeService
GO

CREATE PROCEDURE [dbo].HistorizeService
	@ServiceID INT,
	@HistoryOnUtc datetime,
	@HistoryBy varchar(128)
AS
BEGIN

	begin tran	
	
		INSERT INTO [dbo].ServicesHistory(ServiceID, ParentServiceID, CompanyID, CustomerID, ProvisioningTypeID, ActivatedOnUtc, ExpiresOnUtc, DeactivatedOnUtc, ClassOfServiceID, Quantity, ServiceStatusID, OrderID, HistoryOnUtc, HistoryBy)
		select ServiceID, ParentServiceID, CompanyID, CustomerID, ProvisioningTypeID, ActivatedOnUtc, ExpiresOnUtc, DeactivatedOnUtc, ClassOfServiceID, Quantity, ServiceStatusID, OrderID, @HistoryOnUtc, @HistoryBy
		from [dbo].Services
		where ServiceID = @ServiceID
	
		delete 
		from [dbo].Services
		where ServiceID = @ServiceID
		
	commit tran
	
END

GO
COMMIT