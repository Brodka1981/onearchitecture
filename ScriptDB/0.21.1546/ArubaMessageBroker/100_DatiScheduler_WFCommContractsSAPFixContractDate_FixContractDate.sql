USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFCommContractsSAPFixContractDate
DECLARE	@SchedulerID INT,
		@Name NVARCHAR(250) = 'COMMERCIALCONTRACTS_FIXCONTRACTDATE'
	

IF  EXISTS (SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
BEGIN
	SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)

	UPDATE Scheduler 
	SET Enabled = 0
	WHERE SchedulerID = @SchedulerID
END
GO

COMMIT