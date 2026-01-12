SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'GetSpidDetailsForCustomer') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].GetSpidDetailsForCustomer
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].GetSpidDetailsForCustomer
(
	@CustomerID INT
)
AS
BEGIN
select s.[ServiceID]
	,s.ParentServiceID
	, s.[CustomerID]
	,s.[ActivatedOnUtc] 
	,s.[ExpiresOnUtc]
	, s.[ServiceStatusID]
	, t.[Name] as Statusdesc
	, s.[Login]
	, s.[LoginID] 
	, i.IdentificationTypeId
	, it.Description
	, i.IdentityId as SpidID
	, o.OTPServiceTypeId
	, ot.Description as OTPServiceTypeDesc
	, o.Duration
	, o.CredentialId as OTPExternatID
	, ISNULL(ISNULL(it.Code, ot.Code), sit.Code) as ProductCode
		from services s
		inner join ServiceStatuses t on s.ServiceStatusID = t.ServiceStatusID
		left join SpidIdentityServices i on i.ServiceId = s.ServiceID
		left join SpidIdentificationTypes it on i.IdentificationTypeId = it.Id	
		left join SpidOTPServices o on o.ServiceId = s.ServiceID
		left join SpidOTPTypes ot on o.OTPServiceTypeId = ot.Id
		left join SpidIdentityTypes sit on i.IdentityServiceTypeId = sit.Id
		where s.ClassOfServiceID = 25
		and s.ServiceStatusID in (1,2,7,8,9)
		and s.CustomerID =  @CustomerID
END
GO

COMMIT TRAN