USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[CancelPeriodOfFiberServiceStopGo]    Script Date: 04/10/2021 15:56:40 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CancelPeriodOfFiberServiceStopGo')
    DROP PROCEDURE [dbo].[CancelPeriodOfFiberServiceStopGo]
GO

CREATE PROCEDURE CancelPeriodOfFiberServiceStopGo
	@StopGoID int,
	@CancellationDate Datetime,
	@CancellationUser VARCHAR(50),
	@UserRole VARCHAR(50)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	UPDATE FiberServiceStopGo
	SET
		CancellationDateOnUtc = GETUTCDATE(),
		CancellationUser = @CancellationUser,
		UserRole = @UserRole,
		Discount = NULL
	WHERE FiberServiceStopGoID = @StopGoID
		
END
GO
