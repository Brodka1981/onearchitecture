USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM SYS.OBJECTS WHERE type = 'P' AND name = 'GetSpidServiceForCustomer')
    DROP PROCEDURE [dbo].[GetSpidServiceForCustomer]
GO

CREATE PROCEDURE [dbo].[GetSpidServiceForCustomer]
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
	, sit.Description SpidIdentityTypes_Descr
	, sit.Id SpidIdentityTypes_Id
	, l.L3ServiceTypeId
	, lt.Description as L3ServiceTypeDesc
	, l.Duration as DurationL3
	, l.CredentialId as L3ExternalID
        , i.EncryptedIdentityId as EncryptedIdentityId
		from services s
		inner join ServiceStatuses t on s.ServiceStatusID = t.ServiceStatusID
		left join SpidIdentityServices i on i.ServiceId = s.ServiceID
		left join SpidIdentificationTypes it on i.IdentificationTypeId = it.Id	
		left join SpidIdentityTypes sit on sit.Id = i.IdentityServiceTypeId
		left join SpidOTPServices o on o.ServiceId = s.ServiceID
		left join SpidOTPTypes ot on o.OTPServiceTypeId = ot.Id
		left join SpidL3Services l on l.ServiceId = s.ServiceID
		left join SpidL3Types lt on l.L3ServiceTypeId = lt.Id
		where s.ClassOfServiceID = 25
		and s.ServiceStatusID in (1,2,4,7,8,9,10)
		and s.CustomerID = @CustomerID
END
GO
