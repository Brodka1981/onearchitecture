USE [ArubaMessageBroker]
GO

DECLARE @InitialDate DATETIME = (SELECT InitialDate FROM Scheduler where Name = 'SSL-RENEW')
DECLARE @InitialDateUpdated DATETIME = (SELECT CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, @InitialDate)) + ' 5:10:00.000', 121))
DECLARE @TomorrowNextDate DATETIME = (SELECT CONVERT(DATETIME, CONVERT(VARCHAR, CONVERT(DATE, DATEADD(DAY, 1, GETDATE()))) + ' 5:10:00.000', 121))
DECLARE @SchedulerID INT = (SELECT SchedulerID FROM Scheduler WHERE Name = 'SSL-RENEW')

PRINT 'UPDATE SCHEDULER ID:' + (CAST(@SchedulerID AS VARCHAR(100)))
PRINT 'SET NEXT DATE TO:' + (CAST(@TomorrowNextDate AS VARCHAR(100)))
PRINT 'SET INITIAL DATE UPDATED TO:' + (CAST(@InitialDateUpdated AS VARCHAR(100)))

UPDATE Scheduler
   SET NextDate = @TomorrowNextDate, InitialDate = @InitialDateUpdated
 WHERE SchedulerID = @SchedulerID
GO
