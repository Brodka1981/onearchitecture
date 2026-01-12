use [ArubaDelivery]

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateStopGoWithRadiusResponse')
    DROP PROCEDURE [dbo].[UpdateStopGoWithRadiusResponse]
GO

CREATE PROCEDURE [dbo].[UpdateStopGoWithRadiusResponse]
	@StopGoId INT,
	@RadiusResponse INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @DateToday DATETIME = GETUTCDATE();
	UPDATE [dbo].[FiberServiceStopGo] SET RadiusProcessedDateOnUtc = @DateToday,
											RadiusProcessedResponse = @RadiusResponse
	WHERE FiberServiceStopGoID = @StopGoId;
END