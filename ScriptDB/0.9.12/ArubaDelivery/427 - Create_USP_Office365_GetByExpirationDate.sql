USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetServiceExpiredDate]    Script Date: 04/08/2015 10:00:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Office365_GetByExpirationDate')
	DROP PROCEDURE dbo.[USP_Office365_GetByExpirationDate]
GO

CREATE PROCEDURE [dbo].[USP_Office365_GetByExpirationDate]
	@ExpirationStartDate DateTime = NULL,
	@ExpirationEndDate DateTime = NULL
AS
BEGIN
	
	DECLARE @StartExpirationOnlyDate DATETIME
	SET @StartExpirationOnlyDate =  DATEADD(dd, 0, DATEDIFF(dd, 0, @ExpirationStartDate))

	  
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
	INNER JOIN dbo.Services S on S.ServiceID = o3s.ServiceID
	INNER JOIN dbo.ServiceStatuses ST on S.ServiceStatusID = st.ServiceStatusID
	INNER JOIN dbo.ClassesOfService cof ON cof.ClassOfServiceID = s.ClassOfServiceID
	LEFT JOIN dbo.ClassOfServiceMappings M on M.ClassOfServiceId = S.ClassOfServiceID AND M.CompanyId=S.CompanyID
    WHERE (S.ExpiresOnUtc >= ISNULL(@StartExpirationOnlyDate,S.ExpiresOnUtc)) and (S.ExpiresOnUtc <= ISNULL(@ExpirationEndDate, S.ExpiresOnUtc))
		  AND S.ServiceStatusID NOT IN(7,10,9)
		  
  
END

GO


