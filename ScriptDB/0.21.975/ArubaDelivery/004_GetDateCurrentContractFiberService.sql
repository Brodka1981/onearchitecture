USE [ArubaDelivery]
GO

-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetDateCurrentContractFiberService')
    DROP PROCEDURE [dbo].[GetDateCurrentContractFiberService]
GO

CREATE PROCEDURE GetDateCurrentContractFiberService
	-- Add the parameters for the stored procedure here
	@ServiceID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
DECLARE @StartDateContractOnUtc Datetime =(SELECT ActivatedOnUtc
												FROM [Services]
												WHERE ServiceID = @ServiceID);

	DECLARE @ReferenceDate DATETIME = GETUTCDATE();
	DECLARE @IsStartDateContractOnLeapDay BIT = (SELECT 1 WHERE DAY(@StartDateContractOnUtc)=29 AND MONTH(@StartDateContractOnUtc)=2)
	DECLARE @RenewCount INT = 0;

	WHILE DATEADD(YEAR, @RenewCount + 1, @StartDateContractOnUtc) < @ReferenceDate
	BEGIN
		IF @IsStartDateContractOnLeapDay = 1 AND @RenewCount = 0
			SET @StartDateContractOnUtc = DATEADD(DAY, -1, @StartDateContractOnUtc)

		SET @RenewCount = @RenewCount + 1
	END

	DECLARE @CurrentStartDateContract DATETIME = DATEADD(YEAR, @RenewCount, @StartDateContractOnUtc);
	DECLARE @CurrentStopDateContract DATETIME = DATEADD(YEAR, @RenewCount+1, @StartDateContractOnUtc);

	SELECT @CurrentStartDateContract AS CurrentStartDateContract,
		@CurrentStopDateContract AS CurrentStopDateContract,
		@StartDateContractOnUtc AS FirstStartDateContract

END
GO
