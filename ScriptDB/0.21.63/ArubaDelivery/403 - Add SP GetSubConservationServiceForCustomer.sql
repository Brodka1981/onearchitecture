SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSubConservationServiceForCustomer') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].GetSubConservationServiceForCustomer
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].GetSubConservationServiceForCustomer
(
	@CustomerID INT
)
AS
BEGIN
	select s.[ServiceID], s.[CustomerID],s.[ActivatedOnUtc] ,s.[ExpiresOnUtc], s.[ServiceStatusID], t.[Name]
		from services s
		inner join ServiceStatuses t on s.ServiceStatusID = t.ServiceStatusID		
		where s.ClassOfServiceID = 24
		and s.ServiceStatusID in (1,2,7,8,9)
		and s.CustomerID = @CustomerID
END
GO

COMMIT TRAN