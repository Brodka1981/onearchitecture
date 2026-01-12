use ArubaMessageBroker
go

if not exists(select 1 from sys.columns where object_id = object_id('SchedulerExecutions') and name='ServerIP') begin
	alter table SchedulerExecutions add ServerIP varchar(50) null
end
go


if not exists(select 1 from sys.columns where object_id = object_id('SchedulerExecutions') and name='ConsoleID') begin
	alter table SchedulerExecutions add ConsoleID varchar(50) null
end
go

