set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_GetEventSubscribers')
	drop proc USP_GetEventSubscribers
go

create proc [dbo].[USP_GetEventSubscribers] (
	@EventRaisedID int ) as

select	EventSubscribers.EventName,
	EventSubscribers.SubscriberID,
	EventSubscribers.CompanyCode,
	EventSubscribers.BrandCode,
	EventSubscribers.UserName,
	EventSubscribers.WorkflowClassAssembly,
	EventSubscribers.WorkflowClassName
from	EventSubscribers
	inner join EventRaised
		on EventRaised.EventName = EventSubscribers.EventName
where	EventRaised.EventRaisedID = @EventRaisedID

and	(EventSubscribers.CompanyCode is null or EventSubscribers.CompanyCode = EventRaised.CompanyCode)
and	(EventSubscribers.BrandCode is null or EventSubscribers.BrandCode = EventRaised.BrandCode)
and	(EventSubscribers.UserName is null or EventSubscribers.UserName = EventRaised.UserName)

order by EventSubscribers.SubscriberID

go

commit
