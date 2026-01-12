USE [ArubaMessageBroker]
GO

BEGIN TRANSACTION
-- WFMigrateContractExpired
DECLARE @SchedulerID INT,
        @Name NVARCHAR(250)     = 'COMMERCIALCONTRACTS_MIGRATECONTRACTSEXPIRED',
        @InitialDate DATETIME   = DATEADD(DD,1,DATEADD(HH,6,CAST(CAST(GETDATE()AS DATE)AS DATETIME)))
    

BEGIN
    SET @SchedulerID = (SELECT SchedulerID FROM [ArubaMessageBroker].[dbo].[Scheduler] WHERE [Name] = @Name)

    UPDATE Scheduler 
    SET InitialDate = @InitialDate
    WHERE SchedulerID = @SchedulerID
END
GO

COMMIT