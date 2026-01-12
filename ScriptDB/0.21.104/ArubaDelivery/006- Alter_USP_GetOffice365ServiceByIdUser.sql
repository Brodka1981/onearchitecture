USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[GetOffice365ServiceByIdUser]    Script Date: 08/02/2017 18:14:53 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[GetOffice365ServiceByIdUser]
	@CustomerId INT,
	@Statuses varchar(100) = NULL,
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,	
	@totRec INT OUTPUT
as
begin

DECLARE @Licenses TABLE (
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
	PrimaryDomainName varchar(max),
	RecordTXT varchar(max),
	RecordTXTVerified bit not null,
	DomainConfigurationTypeID int
)

;WITH CTE_O365 AS (
	SELECT 
		O365.ServiceID AS LicenseId,
		CAST(CASE WHEN Ser.ServiceStatusID NOT IN (2,4) THEN 1 ELSE 0 END AS BIT) AS IsRenewable,
			CASE 
				WHEN Ser.ServiceStatusID IN (1, 7, 8) THEN 1 -- TO BE ACTIVATED/TO BE PAID
				WHEN Ser.ServiceStatusID IN (2,9) THEN 2 -- ACTIVATED					
				WHEN Ser.ServiceStatusID = 3 THEN 3 -- EXPIRING
				WHEN Ser.ServiceStatusID = 4 OR Ser.ServiceStatusID = 6  THEN 4	-- SUSPENDED
				WHEN Ser.ServiceStatusID = 10 THEN 10 -- DELETED
				WHEN Ser.ServiceStatusID = 11 THEN 11 -- ERROR
			END AS StatusType,
		5 AS ServiceType,
		CoSer.ClassOfServiceID AS LicenseType,
		Ser.CreatedOnUtc AS CreationDate,
		Ser.ActivatedOnUtc AS ActivationDate,
		Ser.ExpiresOnUtc AS ExpirationDate,
		Ser.DeactivatedOnUtc AS CancelationDate,
		CoSer.Description AS ProductDescription,
		Ser.Quantity AS LicenseCount,
		map.ProductCode,
		O365.PrimaryDomainName,
		O365.DomainConfigurationTypeID,
		O365.RecordTXT,
		O365.RecordTXTVerified
	FROM Office365Services O365 
	INNER JOIN Services Ser ON O365.ServiceID = Ser.ServiceID 
	INNER JOIN ClassesOfService CoSer ON Ser.ClassOfServiceID = CoSer.ClassOfServiceID
	INNER JOIN ClassOfServiceMappings map ON map.ClassOfServiceId = CoSer.ClassOfServiceID and map.CompanyId=Ser.CompanyID
	WHERE ser.LoginID = @CustomerId AND (@Statuses IS NULL OR Ser.ServiceStatusID IN (SELECT Item FROM fn_SplitString(@Statuses, ',')))
)



INSERT INTO @Licenses 
SELECT 
	ROW_NUMBER() OVER ( ORDER BY 
						CASE  WHEN @SortBy='Status' and @SortMode='asc' then StatusType END ASC,
						CASE  WHEN @SortBy='Status' and @SortMode='desc' then StatusType END DESC,
						CASE  WHEN @SortBy='ExpirationDate' and @SortMode='asc' then ExpirationDate END ASC,
						CASE  WHEN @SortBy='ExpirationDate' and @SortMode='desc' then ExpirationDate END DESC,
						CASE  WHEN @SortBy='ActivationDate' and @SortMode='asc' then ActivationDate END ASC,
						CASE  WHEN @SortBy='ActivationDate' and @SortMode='desc' then ActivationDate END DESC
						) AS RowNum,
	LicenseId, IsRenewable, StatusType, ServiceType, LicenseType, CreationDate, ActivationDate, ExpirationDate, CancelationDate, 
	ProductDescription, LicenseCount, ProductCode, PrimaryDomainName, RecordTXT, RecordTXTVerified, DomainConfigurationTypeID
from CTE_O365

SELECT @TotRec = COUNT(LicenseId)
FROM @Licenses

SELECT  A.LicenseId, 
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
		A.PrimaryDomainName,
		A.RecordTXT,
		A.RecordTXTVerified,
		A.DomainConfigurationTypeID
FROM    @Licenses A
WHERE  (@CurrentPage is null or (A.RowNum>=((@CurrentPage-1)*@PageSize)+1)) 
AND    (@CurrentPage is null or (A.RowNum<=((@CurrentPage)*@PageSize)))
  
END