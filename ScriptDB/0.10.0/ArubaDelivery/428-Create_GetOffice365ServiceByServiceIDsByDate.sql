IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetOffice365ServiceByServiceIDsByDate]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[GetOffice365ServiceByServiceIDsByDate]
GO


CREATE PROCEDURE [dbo].[GetOffice365ServiceByServiceIDsByDate]	
	@ServiceIDs varchar(max),
	@ExpirationStartDate DateTime = NULL,
	@ExpirationEndDate DateTime = NULL
AS
BEGIN
	  
	SELECT o3s.[ServiceID]
	      ,s.ServiceStatusID
	      ,[CompanyName]
	      ,[FirstName]
	      ,[LastName]
	      ,[Address1]
	      ,[Address2]
	      ,[Country]
	      ,[City]
	      ,[Province]
	      ,[ZipCode]
	      ,[Phone]
	      ,[PrimaryDomainName]
	      ,[EmailAddress]
	      ,S.Quantity
	      ,[CreatedOnUtc]
	      ,[CreatedBy]
	      ,[ProvisionedOnUtc]
	      ,[ProvisionedBy]
	      ,[Duration]
	      ,[UserID]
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
		  and (S.ExpiresOnUtc >= ISNULL(@ExpirationStartDate,S.ExpiresOnUtc)) 
		  and (S.ExpiresOnUtc <= ISNULL(@ExpirationEndDate, S.ExpiresOnUtc))
		  
  
END
