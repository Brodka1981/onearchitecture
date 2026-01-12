USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'UpdateStopGoWithBilledDateAndDiscount')
    DROP PROCEDURE [dbo].[UpdateStopGoWithBilledDateAndDiscount]
GO

CREATE PROCEDURE [dbo].[UpdateStopGoWithBilledDateAndDiscount]
	@StopGoID INT,
	@BilledDate DateTime,
	@Discount money,
	@IDOrder INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF ((SELECT BilledDateOnUtc FROM [dbo].[FiberServiceStopGo] WHERE FiberServiceStopGoID = @StopGoID) IS NULL)
		UPDATE [dbo].[FiberServiceStopGo] SET BilledDateOnUtc = @BilledDate, Discount = @Discount, IDOrder = @IDOrder  WHERE FiberServiceStopGoID = @StopGoID;
END
GO
