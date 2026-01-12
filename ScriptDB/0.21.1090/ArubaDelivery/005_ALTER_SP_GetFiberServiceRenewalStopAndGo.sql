USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRenewalStopAndGo')
	DROP PROCEDURE [dbo].[GetFiberServiceRenewalStopAndGo]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceRenewalStopAndGo]
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @CurrentDateOnUtc DATE = CAST(GETUTCDATE() AS DATE); 
	DECLARE @DatePlusOneYear DATE = CAST(DATEADD(YEAR, 1, @CurrentDateOnUtc) AS DATE);
	DECLARE @LastDatePossibleToProgramStopGo DATE = CAST(DATEADD(DAY, -31, @DatePlusOneYear) AS DATE); --ToShow

	--Retrieve active contracts with renew date = today
	SELECT		SF.[ServiceID], @LastDatePossibleToProgramStopGo AS RenewContractDate
	FROM		[FiberServiceTypes] FST
	INNER JOIN 	[FiberServices] SF 
			ON 	FST.[Id] = SF.[FiberServiceType]
	INNER JOIN 	[Services] S 
			ON 	SF.[ServiceID] = S.[ServiceID]
	WHERE		CAST(DATEADD(YEAR, (YEAR(@CurrentDateOnUtc) - YEAR(S.ActivatedOnUtc)), S.ActivatedOnUtc) AS DATE) = @CurrentDateOnUtc
			AND DATEDIFF(DAY, S.ActivatedOnUtc, @CurrentDateOnUtc) > 0
			AND	S.[DeactivatedOnUtc] IS NULL
			AND FST.EnableStopGo = 1
END
