USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetServiceExpiredDate]    Script Date: 04/08/2015 10:00:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_GetOffice365ActiveStats')
	DROP PROCEDURE dbo.[USP_GetOffice365ActiveStats]
GO

CREATE PROCEDURE USP_GetOffice365ActiveStats
	-- Add the parameters for the stored procedure here
	@ActiveDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    SELECT SUM(TotalCount) as TotalCount, ClassOfService
	FROM
	(	
		--active at this moment
		SELECT  SUM(Quantity) as TotalCount, c.Description as ClassOfService
		FROM dbo.Services s
		INNER JOIN dbo.ClassesOfService c ON c.ClassOfServiceID = s.ClassOfServiceID
		WHERE ActivatedOnUtc < @ActiveDate AND DeactivatedOnUtc IS NULL
		AND s.ClassOfServiceID IN(3,4,5)
		GROUP BY c.Description

		UNION ALL

		--was active in the past
		SELECT SUM(Quantity) as TotalCount, c.Description as ClassOfService
		FROM dbo.Services s
		INNER JOIN dbo.ClassesOfService c ON c.ClassOfServiceID = s.ClassOfServiceID
		WHERE ActivatedOnUtc < @ActiveDate AND DeactivatedOnUtc >= @ActiveDate
		AND ActivatedOnUtc < DeactivatedOnUtc AND s.ClassOfServiceID IN(3,4,5)

		GROUP BY c.Description
	) T
	GROUP BY ClassOfService
END
GO


