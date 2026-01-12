USE [ArubaMessageBroker]
GO

UPDATE [dbo].[Scheduler]
   SET [Enabled] = 1     
   WHERE Name = 'EXPIRINGSERVICES_MAIN'
   

GO
