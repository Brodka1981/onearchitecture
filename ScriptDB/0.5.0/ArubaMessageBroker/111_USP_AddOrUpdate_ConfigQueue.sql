set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_AddOrUpdate_ConfigQueue')
	drop proc USP_AddOrUpdate_ConfigQueue
go

create proc USP_AddOrUpdate_ConfigQueue (
	@Name varchar(50),
	@IsEnabled bit,
	@IsDefault int,
	@ConsumerInstances int,
	@DeadLetterQueueTTLSec int = 600 ) as

declare	@ExchangeName varchar(255) = 'aruba.exchange.' + lower(@Name),
	@QueueName varchar(255) = 'aruba.queue.' + lower(@Name),
	@ExchangeNameDL varchar(255) = 'aruba.exchange.' + lower(@Name) + '.err',
	@QueueNameDL varchar(255) = 'aruba.queue.' + lower(@Name) + '.err'
	
if not exists (select	1 
		from	ConfigQueue 
		where	Name = @Name ) begin
	
	insert into ConfigQueue (Name, IsEnabled, IsDefault, ConsumerInstances, ExchangeName, QueueName, ExchangeNameDL, QueueNameDL, DeadLetterQueueTTLSec)
	values (@Name, @IsEnabled, @IsDefault, @ConsumerInstances, @ExchangeName, @QueueName, @ExchangeNameDL, @QueueNameDL, @DeadLetterQueueTTLSec)
	
end
else begin
	
	update ConfigQueue set
		IsEnabled = @IsEnabled,
		IsDefault = @IsDefault,
		ConsumerInstances = @ConsumerInstances
	where	Name = @Name
	
	and	(IsEnabled <> @IsEnabled
		or IsDefault <> @IsDefault
		or ConsumerInstances <> @ConsumerInstances)
	
end

if @IsDefault = 1 begin
	update ConfigQueue set
		IsDefault = 0
	where Name <> @Name
	and IsDefault <> 0
end
go

commit

