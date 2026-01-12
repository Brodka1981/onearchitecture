USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_PutScheduler')
 		DROP PROCEDURE [dbo].[USP_Infrastructure_PutScheduler]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_PutScheduler]
	@SchedulerID int,
	@Enabled bit,
	@NextDate datetime,
	@InitialDate datetime,
	@NextQuantity int,
	@UM char(2),
	@ConsoleID int,
	@ExpiryDate datetime = null
AS
BEGIN
	UPDATE [dbo].[Scheduler]
		SET Enabled = ISNULL(@Enabled, Enabled), 
			NextDate = ISNULL(@NextDate, NextDate), 
			InitialDate = ISNULL(@InitialDate, InitialDate), 
			NextQuantity = ISNULL(@NextQuantity, NextQuantity), 
			UM = ISNULL(@UM, UM),
			ConsoleID = ISNULL(@ConsoleID, ConsoleID),
			ExpiryDate = @ExpiryDate
		WHERE [SchedulerID] = @SchedulerID
END
