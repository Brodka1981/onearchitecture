USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFChangeServicesActivationStatuses
DECLARE @SchedulerID INT,
		@Name NVARCHAR(250) = 'COMMERCIALCONTRACTS_CHANGE_SERVICES_ACTIVATION_STATUSES',
        --
		@ExpiryDate DATETIME=DATEADD(ss,-1,CAST(CAST('2023-07-01' AS DATE)AS DATETIME))
		--
IF EXISTS (SELECT 1 FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)
BEGIN
	SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)

	UPDATE Scheduler 
	SET ExpiryDate=@ExpiryDate
	WHERE SchedulerID = @SchedulerID
END
GO

COMMIT

