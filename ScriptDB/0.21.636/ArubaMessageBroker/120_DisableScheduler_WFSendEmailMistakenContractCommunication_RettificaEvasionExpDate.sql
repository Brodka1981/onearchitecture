USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFSendEmailMistakenContractCommunication
DECLARE @SchedulerID INT,
		@Name NVARCHAR(250) = 'COMMERCIALCONTRACTS_RETTIFICAEVASIONEXPDATE',
        --
		@Enabled BIT = 0
		--
IF EXISTS (SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
BEGIN
	SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)

	UPDATE Scheduler 
	SET Enabled=@Enabled
	WHERE SchedulerID = @SchedulerID
END
GO

COMMIT