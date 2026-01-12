USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetStopGoHistory')
    DROP PROCEDURE [dbo].[GetStopGoHistory]
GO

CREATE PROCEDURE [dbo].[GetStopGoHistory]
	@ServiceID INT,
	@CurrentStartDateContract Datetime,
	@CurrentStopDateContract Datetime,
	@ExcludeStopGoCancelled bit = 1
AS
BEGIN
	SET NOCOUNT ON;
	
	--Get today date
	DECLARE @CurrentDateOnUtc Datetime = GETUTCDATE();
	SELECT SG.[FiberServiceStopGoID],
		SG.[ServiceID],
		SG.[StartDateOnUtc],
		SG.[EndDateOnUtc],
		SG.[CreationDateOnUtc],
		SG.[CancellationDateOnUtc], 
		SG.[FiberServiceProfileID],
		SG.[RadiusProcessedDateOnUtc],
		SG.[Discount],
		SG.[IDOrder],
		(CASE
			WHEN (SG.StartDateOnUtc >= @CurrentStartDateContract AND SG.EndDateOnUtc <= @CurrentStopDateContract) THEN
				CASE
					WHEN @CurrentDateOnUtc <  SG.StartDateOnUtc AND @CurrentDateOnUtc <  SG.EndDateOnUtc THEN 1 --IsScheduled
					WHEN @CurrentDateOnUtc >= SG.StartDateOnUtc AND @CurrentDateOnUtc <= SG.EndDateOnUtc THEN 2 --IsActive
					WHEN @CurrentDateOnUtc >  SG.StartDateOnUtc AND @CurrentDateOnUtc >  SG.EndDateOnUtc THEN 3 --IsDone
				END
			ELSE 4 --IsDoneInThePast
		END) AS Status,
		((CASE 
			WHEN @CurrentDateOnUtc <  SG.StartDateOnUtc AND @CurrentDateOnUtc <  SG.EndDateOnUtc THEN 0 --IsScheduled
			WHEN @CurrentDateOnUtc >= SG.StartDateOnUtc AND @CurrentDateOnUtc <= SG.EndDateOnUtc THEN (DATEDIFF(DAY, SG.StartDateOnUtc, @CurrentDateOnUtc)) --IsActive
			WHEN @CurrentDateOnUtc >  SG.StartDateOnUtc AND @CurrentDateOnUtc > SG.EndDateOnUtc THEN 30 --IsDone
		END)) AS TotalDaysUsed,
		SG.[BilledDateOnUtc]
	FROM [FiberServiceStopGo] SG 
	WHERE SG.ServiceID = @ServiceID AND 
		((@ExcludeStopGoCancelled = 1 AND SG.[CancellationDateOnUtc] IS NULL) OR
		(@ExcludeStopGoCancelled = 0 AND SG.[CancellationDateOnUtc] IS NOT NULL))	
	ORDER BY StartDateOnUtc DESC
END

GO


