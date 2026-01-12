set XACT_ABORT on
begin tran
go

if exists (select 1 from sys.procedures where name = 'USP_AddOrUpdate_WorkflowOperationOption')
	drop proc USP_AddOrUpdate_WorkflowOperationOption
go

create proc USP_AddOrUpdate_WorkflowOperationOption (
	@WorkflowClassName varchar(250),
	@OperationClassName varchar(250),
	@CompanyID int,
	
	@MaxAttemps int,
	@NextAttempDelaySec int ) as

if not exists (select	1 
		from	WorkflowOperationOption 
		where	isnull(WorkflowClassName, '.') = isnull(@WorkflowClassName, '.')
		and	isnull(OperationClassName, '.') = isnull(@OperationClassName, '.')
		and	isnull(CompanyID, -1) = isnull(@CompanyID, -1) ) begin
	
	insert into WorkflowOperationOption (WorkflowClassName, OperationClassName, CompanyID, MaxAttemps, NextAttempDelaySec)
	values (@WorkflowClassName, @OperationClassName, @CompanyID, @MaxAttemps, @NextAttempDelaySec)
	
end
else begin
	
	update WorkflowOperationOption set
		MaxAttemps = @MaxAttemps,
		NextAttempDelaySec = @NextAttempDelaySec
	where	isnull(WorkflowClassName, '.') = isnull(@WorkflowClassName, '.')
	and	isnull(OperationClassName, '.') = isnull(@OperationClassName, '.')
	and	isnull(CompanyID, -1) = isnull(@CompanyID, -1)
	
	and	(MaxAttemps <> @MaxAttemps or NextAttempDelaySec <> @NextAttempDelaySec)
	
end
go

commit

