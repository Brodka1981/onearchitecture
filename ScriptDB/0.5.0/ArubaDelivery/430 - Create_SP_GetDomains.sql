SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDomains')
	DROP PROCEDURE dbo.[GetDomains]
GO

CREATE PROCEDURE [dbo].[GetDomains]
	@CustomerID INT = NULL,
	@CertifiedOnly BIT = 0,
	@PageSize INT = 10,
	@PageNumber INT = 1,
	@TotRec INT OUTPUT
AS
BEGIN
	SELECT * 
	FROM
		(SELECT
			S.CustomerID,
			D.DomainName,
			CAST(CASE WHEN C.ServiceID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsCertified,
			C.DomainCertificationTypeID,
			S.ActivatedOnUtc,
			S.DeactivatedOnUtc,
			ROW_NUMBER() OVER(ORDER BY D.ServiceID) AS RowNum
		FROM
			[dbo].[DomainServices] AS D
			INNER JOIN [dbo].[Services] AS S ON D.ServiceID = S.ServiceID
			LEFT JOIN [dbo].[DomainCertificationServices] AS C ON D.ServiceID = C.ServiceID
		WHERE
			(@CustomerID IS NULL OR S.CustomerID = @CustomerID)
			AND (@CertifiedOnly = 0 OR @CertifiedOnly IS NULL OR C.ServiceID IS NOT NULL)) AS A
	WHERE
		(@PageNumber IS NULL OR (RowNum >= ((@PageNumber - 1) * @PageSize) + 1))
		AND (@PageNumber IS NULL OR (RowNum <= ((@PageNumber) * @PageSize)))

	SELECT
		@TotRec = COUNT(*)
	FROM
		[dbo].[DomainServices] AS D
		INNER JOIN [dbo].[Services] AS S ON D.ServiceID = S.ServiceID
		LEFT JOIN [dbo].[DomainCertificationServices] AS C ON D.ServiceID = C.ServiceID
	WHERE
		(@CustomerID IS NULL OR S.CustomerID = @CustomerID)
		AND (@CertifiedOnly = 0 OR @CertifiedOnly IS NULL OR C.ServiceID IS NOT NULL)
END
GO
COMMIT