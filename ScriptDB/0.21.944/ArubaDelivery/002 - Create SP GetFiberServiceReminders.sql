USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceReminders')
    DROP PROCEDURE [dbo].[GetFiberServiceReminders]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceReminders]
(
	@ServiceId INT,
    @ReminderCode VARCHAR(255)
)
AS
BEGIN
  
    SELECT 
        ReminderCode,
        ReminderContext,
        ProcessedOnUtc
	FROM FiberServiceReminders
	WHERE FiberServiceId = @ServiceId AND ReminderCode = @ReminderCode
    
END