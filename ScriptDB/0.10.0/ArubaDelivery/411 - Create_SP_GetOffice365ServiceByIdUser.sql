USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceByIdUser]    Script Date: 03/26/2015 15:41:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetOffice365ServiceByIdUser')
	DROP PROCEDURE dbo.[GetOffice365ServiceByIdUser]
GO

CREATE PROCEDURE [dbo].[GetOffice365ServiceByIdUser]
				@CustomerId INT,
	@Statuses varchar(100) = NULL,
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,	
	@totRec INT OUTPUT
as
begin

CREATE TABLE #Licenses (
	RowNum INT not null,
	LicenseId INT, 
	IsRenewable BIT, 
	StatusType INT, 
	ServiceType INT, 
	LicenseType INT,
	CreationDate Datetime, 
	ActivationDate Datetime, 
	ExpirationDate Datetime, 
	CancelationDate Datetime, 
	ProductDescription varchar(max), 
	LicenseCount int,
	ProductCode varchar(max),
	PrimaryDomainName varchar(max)
)

IF 1 = 2 
SELECT 0 AS LicenseId, 
	CAST(0 AS BIT) AS IsRenewable, 
	0 AS StatusType, 
	0 AS ServiceType, 
	0 AS LicenseType,
	GETDATE() AS CreationDate, 
	GETDATE() AS ActivationDate, 
	GETDATE() AS ExpirationDate, 
	GETDATE() AS CancelationDate, 
	'' AS ProductDescription, 
	0 AS LicenseCount,
	'' AS ProductCode,
	'' AS PrimaryDomainName
		
;WITH CTE_O365 AS (
	SELECT 
		O365.ServiceID AS LicenseId,
		CAST(CASE WHEN Ser.ActivatedOnUtc IS NOT NULL AND Ser.DeactivatedOnUtc IS NULL AND Ser.ServiceStatusID NOT IN (1,7) THEN 1 ELSE 0 END AS BIT) AS IsRenewable,
			CASE 
				WHEN Ser.ServiceStatusID IN (1, 7, 8) THEN 1 -- TO BE ACTIVATED/TO BE PAID
				WHEN Ser.ServiceStatusID IN (2,9) THEN 2 -- ACTIVATED					
				WHEN Ser.ServiceStatusID = 3 THEN 3 -- EXPIRING
				WHEN Ser.ServiceStatusID = 4 OR Ser.ServiceStatusID = 6  THEN 4	-- SUSPENDED
				WHEN Ser.ServiceStatusID = 10 THEN 10 -- DELETED
			END AS StatusType,
			5 AS ServiceType,
			CoSer.ClassOfServiceID AS LicenseType,
			O365.CreatedOnUtc AS CreationDate,
			Ser.ActivatedOnUtc AS ActivationDate,
			Ser.ExpiresOnUtc AS ExpirationDate,
			Ser.DeactivatedOnUtc AS CancelationDate,
			CoSer.Description AS ProductDescription,
			Ser.Quantity AS LicenseCount,
			map.ProductCode,
			O365.PrimaryDomainName
	FROM [dbo].[Office365Services] O365 
		JOIN [dbo].[Services] Ser ON O365.ServiceID = Ser.ServiceID 
		JOIN [dbo].[ClassesOfService] CoSer ON Ser.ClassOfServiceID = CoSer.ClassOfServiceID
		JOIN [dbo].ClassOfServiceMappings map ON map.ClassOfServiceId = CoSer.ClassOfServiceID and map.CompanyId=Ser.CompanyID
	WHERE O365.UserID = @CustomerId AND (@Statuses IS NULL OR Ser.ServiceStatusID IN (SELECT Item FROM dbo.fn_SplitString(@Statuses, ',')))
)



INSERT INTO #Licenses 
Select 
	ROW_NUMBER() OVER ( ORDER BY 
							CASE  WHEN @SortBy='Status' and @SortMode='asc' then StatusType END ASC,
							  CASE  WHEN @SortBy='Status' and @SortMode='desc' then StatusType END DESC,
							  CASE  WHEN @SortBy='ExpirationDate' and @SortMode='asc' then ExpirationDate END ASC,
							  CASE  WHEN @SortBy='ExpirationDate' and @SortMode='desc' then ExpirationDate END DESC,
							  CASE  WHEN @SortBy='ActivationDate' and @SortMode='asc' then ActivationDate END ASC,
							  CASE  WHEN @SortBy='ActivationDate' and @SortMode='desc' then ActivationDate END DESC
								) AS RowNum,LicenseId, 	IsRenewable, StatusType, ServiceType, LicenseType, CreationDate, ActivationDate, ExpirationDate, CancelationDate, 
								ProductDescription, LicenseCount, ProductCode, PrimaryDomainName
from CTE_O365

SELECT @TotRec = COUNT(LicenseId)
FROM #Licenses

SELECT 
	A.LicenseId, 
	CAST(A.IsRenewable AS BIT) AS IsRenewable, 
	A.StatusType, 
	A.ServiceType, 
	A.LicenseType,
	A.CreationDate, 
	A.ActivationDate, 
	A.ExpirationDate, 
	A.CancelationDate, 
	A.ProductDescription, 
	A.LicenseCount,
	A.ProductCode,
	A.PrimaryDomainName
FROM #Licenses A
WHERE 	(@CurrentPage is null or (A.RowNum>=((@CurrentPage-1)*@PageSize)+1)) 
		AND (@CurrentPage is null or (A.RowNum<=((@CurrentPage)*@PageSize)))
  
  
	drop table #Licenses
END
GO
