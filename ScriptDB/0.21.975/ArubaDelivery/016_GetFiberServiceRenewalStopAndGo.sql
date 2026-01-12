USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceRenewalStopAndGo')
    DROP PROCEDURE [dbo].[GetFiberServiceRenewalStopAndGo]
GO


CREATE PROCEDURE GetFiberServiceRenewalStopAndGo
	
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @CurrentDateOnUtc DATE = CAST(GETUTCDATE() AS DATE);
	DECLARE @CurrentYearAdd1Year varchar(4) = YEAR(@CurrentDateOnUtc) + 1;
	DECLARE @Yesterday DATE = CAST(DATEADD(DAY, -1, @CurrentDateOnUtc) as DATE);
	DECLARE @YesterdayWithoutYear NVARCHAR(5) = CONVERT(varchar(5), CAST(@Yesterday as DATE), 110);
	DECLARE @YesterdayAdd1Year DATE = CAST(DATEADD(DAY, 365, @Yesterday) as DATE);
	DECLARE @LastDatePossibleToProgramStopGo DATE = CAST(DATEADD(DAY, -31, @YesterdayAdd1Year) as DATE);

	SELECT	SF.[ServiceID], @LastDatePossibleToProgramStopGo AS RenewContractDate
	FROM	[FiberServices] SF INNER JOIN [Services] S ON SF.[ServiceID]= S.[ServiceID]
	WHERE	CONVERT(varchar(5), CAST(S.ActivatedOnUtc as DATE), 110) = @YesterdayWithoutYear AND
			S.[DeactivatedOnUtc] IS NULL
END
GO
