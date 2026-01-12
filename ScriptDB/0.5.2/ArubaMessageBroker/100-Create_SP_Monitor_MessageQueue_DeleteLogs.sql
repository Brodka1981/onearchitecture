use ArubaMessageBroker

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Monitor_MessageQueue_DeleteLogs')
    DROP PROCEDURE dbo.[Monitor_MessageQueue_DeleteLogs]
GO

CREATE PROCEDURE [dbo].[Monitor_MessageQueue_DeleteLogs]
    @CountOnly   bit,
	@InsertDateMin datetime,
	@InsertDateMax datetime
	
AS

begin


print 'Eliminazione log di monitoraggio da ArubaMessageBroker.MessageQueue e MessageQueueDetail'

set nocount on

declare @AppName varchar(255) = 'Monitor'
	
declare @MessageID int,
	@Count int = 0,
	@CountDetail int = 0
declare c cursor local static for
	select	MessageID
	from	MessageQueue with(nolock)
	where	AppName = @AppName
	and	IsProcessed = 1
	and	IsRunning = 0
	and	IsToRetry = 0
	and InsertDate between @InsertDateMin and @InsertDateMax
open c
if @CountOnly = 1 begin
	print 'Stima righe da eliminare: ' + cast(@@cursor_rows as varchar)
end
else begin
	fetch next from c into @MessageID
	while @@fetch_status = 0 begin
		
		delete from MessageQueueDetail
		where MessageID = @MessageID
		
		set @CountDetail = isnull(@CountDetail, 0) + @@rowcount
		
		delete from MessageQueue
		where MessageID = @MessageID
		
		set @Count = isnull(@Count, 0) + @@rowcount
		
		fetch next from c into @MessageID
	end
end
close c
deallocate c

if @Count = 0 begin
	print 'Nessun record eliminato'
end
else begin
	print 'Eliminati ' + cast(@Count as varchar) + ' record di log di ' + @AppName
	print 'Eliminati ' + cast(@CountDetail as varchar) + ' record di dettaglio log di ' + @AppName
end

set nocount off

end 
go

