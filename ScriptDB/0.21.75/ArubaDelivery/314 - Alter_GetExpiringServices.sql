USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetExpiringServices')
   EXEC('CREATE PROCEDURE GetExpiringServices AS BEGIN SET NOCOUNT ON; END')
GO

ALTER PROCEDURE [dbo].[GetExpiringServices] 
    @UserID int,
	@DaysBeforeExpire int,
	@SortBy varchar(50),
	@SortMode varchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
IF 1 = 2
	BEGIN
		SELECT
		'' AS MainCategoryCode,
		'' AS SubCategoryCode,
		GETDATE() AS ExpiresOnUtc,
		0 AS ServiceID
		WHERE 1 = 2 
	END	
CREATE TABLE #Services (
	RowNum INT not null,
	MainCategoryCode varchar(100),
	SubCategoryCode varchar(100),
	ExpiresOnUtc DATETIME,
	ServiceID INT
)

CREATE Clustered INDEX  PK_RowNum ON #Services(RowNum)

INSERT INTO #Services 
Select 
	ROW_NUMBER() OVER ( ORDER BY 
							CASE  WHEN @SortBy='ServiceMainCategoryCode'and @SortMode='asc' then MainCategoryCode END ASC,
							CASE  WHEN @SortBy='ServiceMainCategoryCode' and @SortMode='desc' then MainCategoryCode END DESC,	
							CASE  WHEN @SortBy='ServiceExpireDateOnUTC'and @SortMode='asc' then ExpiresOnUTC END ASC,
							CASE  WHEN @SortBy='ServiceExpireDateOnUTC' and @SortMode='desc' then ExpiresOnUTC END DESC,
							CASE  WHEN @SortBy='ServiceDescription'and @SortMode='asc' then SubCategoryCode END ASC,
							CASE  WHEN @SortBy='ServiceDescription' and @SortMode='desc' then SubCategoryCode END DESC,
							CASE  WHEN @SortBy<>'OrderCode' then [ServiceID] END DESC
								) AS RowNum, MainCategoryCode,SubCategoryCode,ExpiresOnUTC, ServiceID 
from 
(

SELECT 'Office365' as MainCategoryCode,
	    csm.ProductCode as SubCategoryCode,
		s.ExpiresOnUtc,
	    o365.ServiceID
	  FROM Office365Services o365 
	  JOIN Services s ON O365.ServiceID = s.ServiceID 
	  JOIN ClassesOfService cs ON s.ClassOfServiceID = cs.ClassOfServiceID
	  JOIN ClassOfServiceMappings csm ON csm.ClassOfServiceId = cs.ClassOfServiceID 
					  and csm.CompanyId=s.CompanyID
	 WHERE s.LoginID = @UserID	 
	   and s.ServiceStatusID<>6	
	   AND ABS(DATEDIFF(DAY, s.ExpiresOnUtc, GETDATE())) <= @DaysBeforeExpire 
UNION ALL
SELECT 'DATACENTER' as MainCategoryCode,
	CASE WHEN dcs.ServiceTypeID = 1 THEN 'DedicatedServer' ELSE
		CASE WHEN dcs.ServiceTypeID = 2 THEN 'Housing' ELSE
			CASE WHEN dcs.ServiceTypeID = 4 THEN 'VPS'
			END
		END
	END as SubCategoryCode,
	s.ExpiresOnUtc,
	dcs.ServiceID
	FROM DataCenterServices dcs 
	JOIN Services s ON s.ServiceID = dcs.ServiceID
	WHERE dcs.UserID = @UserID AND dcs.OfferID is NULL AND (dcs.ServiceTypeID = 4 OR dcs.ServerDismissed = 0) AND dcs.ActiveFlag = 1
	AND ABS(DATEDIFF(DAY, s.ExpiresOnUtc, GETDATE())) <= @DaysBeforeExpire 
) A

	SELECT @TotRec = COUNT(1)
	FROM #Services

	SELECT 
		MainCategoryCode,
		SubCategoryCode,
		ExpiresOnUtc, 
		ServiceID
	FROM #Services
	WHERE (@CurrentPage is null or (RowNum>=((@CurrentPage-1)*@PageSize)+1))
			AND (@CurrentPage is null or (RowNum<=((@CurrentPage)*@PageSize)))

	DROP TABLE #Services
END