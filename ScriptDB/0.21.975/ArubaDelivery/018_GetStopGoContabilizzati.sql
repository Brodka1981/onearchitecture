USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetStopGoContabilizzati')
    DROP PROCEDURE [dbo].[GetStopGoContabilizzati]
GO

CREATE PROCEDURE [dbo].[GetStopGoContabilizzati]
	@ServiceID INT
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
		SG.[Discount],
		SG.[BilledDateOnUtc],
		SG.[IDOrder]
	FROM [FiberServiceStopGo] SG 
	WHERE SG.ServiceID = @ServiceID AND 
		SG.[BilledDateOnUtc] IS NOT NULL
	ORDER BY StartDateOnUtc DESC
END

GO


