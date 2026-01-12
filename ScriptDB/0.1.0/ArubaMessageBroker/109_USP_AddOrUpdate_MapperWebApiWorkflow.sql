set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_AddOrUpdate_MapperWebApiWorkflow')
	drop proc USP_AddOrUpdate_MapperWebApiWorkflow
go

create proc USP_AddOrUpdate_MapperWebApiWorkflow (
	@Controller varchar(50),
	@Action varchar(50),
	@CompanyID int,
	
	@WorkflowClassAssembly varchar(250),
	@WorkflowClassName varchar(250) ) as

if not exists (select	1 
		from	MapperWebApiWorkflow 
		where	Controller = @Controller
		and	Action = @Action
		and	isnull(CompanyID, -1) = isnull(@CompanyID, -1) ) begin
	
	insert into MapperWebApiWorkflow (Controller, Action, CompanyID, WorkflowClassAssembly, WorkflowClassName)
	values (@Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
	
end
else begin
	
	update MapperWebApiWorkflow set
		WorkflowClassAssembly = @WorkflowClassAssembly,
		WorkflowClassName = @WorkflowClassName
	where	Controller = @Controller
	and	Action = @Action
	and	isnull(CompanyID, -1) = isnull(@CompanyID, -1)
	
	and	(WorkflowClassName <> @WorkflowClassName)
	
end
go

commit

