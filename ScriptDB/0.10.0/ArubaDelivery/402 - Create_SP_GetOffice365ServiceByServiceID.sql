USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceByStatus]    Script Date: 03/26/2015 15:37:34 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceByServiceID')
	DROP PROCEDURE dbo.[GetOffice365ServiceByServiceID]
GO

CREATE PROCEDURE [dbo].[GetOffice365ServiceByServiceID]	
	@ServiceID Int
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
	      ,[OrderID]
	      ,st.Name as Office365ServiceStatusName
	      ,s.ExpiresOnUtc
	      ,m.ClassOfServiceId
	      ,m.TechnorailArticleId
	      ,m.ProductCode
		  ,cof.Description
		  ,o3s.UserNameMicrosoft
		  ,o3s.Note
	FROM [ArubaDelivery].[dbo].[Office365Services] O3S		  		  
	inner join dbo.Services S on S.ServiceID = o3s.ServiceID
	inner join dbo.ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN dbo.ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	left join dbo.ClassOfServiceMappings M on M.ClassOfServiceId = S.ClassOfServiceID and M.CompanyId=S.CompanyID
       WHERE o3s.ServiceID = @ServiceID
  
END
GO


