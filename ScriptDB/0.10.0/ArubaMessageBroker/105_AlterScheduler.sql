use ArubaMessageBroker
go

set XACT_ABORT on
begin tran
go

if not exists(select 1 from sys.columns where object_id = object_id('Scheduler') and name = 'UpdateDate') begin
	alter table Scheduler add 
		UpdateDate datetime null
end
go

-----

if exists(select * from sys.foreign_keys where name = 'FK_SchedulerExecutions_Scheduler') begin
	ALTER TABLE dbo.SchedulerExecutions
		DROP CONSTRAINT FK_SchedulerExecutions_Scheduler
end
GO

if exists(select * from sys.foreign_keys where name = 'FK_Scheduler_SchedulerExecutions') begin
	ALTER TABLE dbo.Scheduler
		DROP CONSTRAINT FK_Scheduler_SchedulerExecutions
end
GO

if exists(select * from sys.foreign_keys where name = 'FK_Scheduler_ShedulerExecutions') begin
	ALTER TABLE dbo.Scheduler
		DROP CONSTRAINT FK_Scheduler_ShedulerExecutions
end
GO

if exists(select * from sys.foreign_keys where name = 'FK_ShedulerExecutions_Scheduler') begin
	ALTER TABLE dbo.SchedulerExecutions
		DROP CONSTRAINT FK_ShedulerExecutions_Scheduler
end
go


commit
go
