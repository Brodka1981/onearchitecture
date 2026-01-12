USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetFiberServiceStopGo]    Script Date: 29/09/2021 12:59:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceStopGo')
    DROP PROCEDURE [dbo].[GetFiberServiceStopGo]
GO

CREATE PROCEDURE GetFiberServiceStopGo
	@StopGoID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @CurrentDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	SELECT SG.[FiberServiceStopGoID],
		SG.[ServiceID],
		SG.[StartDateOnUtc],
		SG.[EndDateOnUtc],
		SG.[CreationDateOnUtc],
		SG.[CancellationDateOnUtc],
		SG.[FiberServiceProfileID],
		SG.[RadiusProcessedDateOnUtc],
		((CASE 
			WHEN (@CurrentDateOnUtc >= SG.EndDateOnUtc) THEN (DATEDIFF(DAY, SG.StartDateOnUtc, SG.EndDateOnUtc)) 
			WHEN (@CurrentDateOnUtc < SG.EndDateOnUtc) THEN (DATEDIFF(DAY, SG.StartDateOnUtc, @CurrentDateOnUtc))
		END) + 1 ) AS TotalDaysUsed
	FROM [FiberServiceStopGo] SG 
	WHERE SG.FiberServiceStopGoID = @StopGoID 
END
GO
