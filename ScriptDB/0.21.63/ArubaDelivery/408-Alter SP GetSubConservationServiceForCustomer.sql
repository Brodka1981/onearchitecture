USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSubConservationServiceForCustomer') AND type IN (N'P')) 
	DROP PROCEDURE [dbo].[GetSubConservationServiceForCustomer]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetSubConservationServiceForCustomer]
(
	@CustomerID INT
)
AS
BEGIN
	select s.[ServiceID], s.[CustomerID],s.[ActivatedOnUtc] ,s.[ExpiresOnUtc], s.[ServiceStatusID], t.[Name], s.[Login], s.[LoginID], sc.[UserName]
		from services s
		inner join ServiceStatuses t on s.ServiceStatusID = t.ServiceStatusID	
		left join SubConservationServices sc on s.ServiceId = sc.ServiceId
		where s.ClassOfServiceID = 24
		and s.ServiceStatusID in (1,2,7,8,9)
		and s.CustomerID = @CustomerID
END

GO