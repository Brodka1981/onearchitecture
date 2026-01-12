USE [ArubaMessageBroker]
GO

update [ArubaMessageBroker].[dbo].[Scheduler]
set Enabled = 1
where Name = 'SSL-REVOKE-EXPIRED'
go