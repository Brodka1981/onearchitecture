USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceByServiceIDs')
   EXEC('CREATE PROCEDURE GetOffice365ServiceByServiceIDs AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[GetOffice365ServiceByServiceIDs]	
	@ServiceIDs varchar(255)
AS
BEGIN
	  
	SELECT o3s.[ServiceID]
	      ,s.ServiceStatusID
	      ,s.[CompanyID]
	      ,[PrimaryDomainName]
	      ,S.Quantity
	      ,[CreatedOnUtc]
	      ,[CreatedBy]
	      ,[ProvisionedOnUtc]
	      ,[ProvisionedBy]
	      ,[Duration]
	      ,s.LoginID
	      ,st.Name as Office365ServiceStatusName
	      ,s.ExpiresOnUtc
	      ,m.ClassOfServiceId
	      ,m.TechnorailArticleId
	      ,m.ProductCode
		  ,cof.Description
	FROM [ArubaDelivery].[dbo].[Office365Services] O3S		  		  
	inner join dbo.Services S on S.ServiceID = o3s.ServiceID
	inner join dbo.ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN dbo.ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	left join dbo.ClassOfServiceMappings M on M.ClassOfServiceId = S.ClassOfServiceID and M.CompanyId=S.CompanyID
    WHERE o3s.ServiceID IN(SELECT Item FROM dbo.fn_SplitString(@ServiceIDs, ','))
  
END
