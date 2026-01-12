use ArubaWebApiLog

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Monitor_WebApi_DeleteLogs')
    DROP PROCEDURE dbo.[Monitor_WebApi_DeleteLogs]
GO

CREATE PROCEDURE [dbo].[Monitor_WebApi_DeleteLogs]
    @CountOnly   bit,
	@RequestDateMin datetime,
	@RequestDateMax datetime
	
AS

begin

print 'Eliminazione log di monitoraggio da ArubaWebApiLog.WebApiLog'

set nocount on

declare @Request_AppName varchar(255) = 'Monitor'

declare @LogId int,
	@Count int = 0
declare c cursor local static for
	select	LogId
	from	WebApiLog with(nolock)
	where	Request_AppName = @Request_AppName
	and		Request_Date between @RequestDateMin and @RequestDateMax
open c
if @CountOnly = 1 begin
	print 'Stima righe da eliminare: ' + cast(@@cursor_rows as varchar)
end
else begin
	fetch next from c into @LogId
	while @@fetch_status = 0 begin
		
		delete from WebApiLog
		where LogId = @LogId
		
		set @Count = isnull(@Count, 0) + @@rowcount
		
		fetch next from c into @LogId
	end
end
close c
deallocate c

if @Count = 0 begin
	print 'Nessun record eliminato'
end
else begin
	print 'Eliminati ' + cast(@Count as varchar) + ' record di log di ' + @Request_AppName
end

set nocount off

end 
go
