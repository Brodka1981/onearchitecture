USE [ArubaMessageBroker]
GO

if not exists(select * from information_schema.columns where table_name = 'Scheduler' and column_name = 'FilterConsoleHostIP') begin
	alter table [dbo].[Scheduler] ADD [FilterConsoleHostIP] nvarchar(50) null
end
go

if not exists(select * from information_schema.columns where table_name = 'Scheduler' and column_name = 'FilterConsoleHostName') begin
	alter table [dbo].[Scheduler] ADD [FilterConsoleHostName] nvarchar(250) null
end
go
