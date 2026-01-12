USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[InsertFiberServiceStopGo]    Script Date: 04/10/2021 15:56:40 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'InsertFiberServiceStopGo')
    DROP PROCEDURE [dbo].[InsertFiberServiceStopGo]
GO

CREATE PROCEDURE [dbo].[InsertFiberServiceStopGo]
	@ServiceID int,
	@StartDate DateTime, 
	@EndDate DateTime,
	@ProfileID int
AS
BEGIN
	DECLARE @StopGoID int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreationDateOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO FiberServiceStopGo(ServiceID, StartDateOnUtc, EndDateOnUtc, CreationDateOnUtc, FiberServiceProfileID)
	VALUES (@ServiceID, @StartDate, @EndDate, @CreationDateOnUtc, @ProfileID)
	
	SET @StopGoID = SCOPE_IDENTITY();

	SELECT @StopGoID AS StopGoID
END

GO


