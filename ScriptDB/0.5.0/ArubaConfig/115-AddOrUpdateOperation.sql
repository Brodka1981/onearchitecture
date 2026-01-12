-- OBSOLETE!


--set XACT_ABORT on
--begin tran
--go

--if exists (select 1 from sys.procedures where name = 'AddOrUpdateOperation')
--	drop proc AddOrUpdateOperation
--go

--create proc AddOrUpdateOperation
--	(@ServiceName varchar(64),
--	@OperationName varchar(64),
	
--	@RoleID1 int = null,
--	@RoleID2 int = null,
--	@RoleID3 int = null,
--	@RoleID4 int = null,
--	@RoleID5 int = null) as

--set nocount on

--declare @OperationID int,
--	@RoleID int,
--	@IsAllowed bit

--select	@OperationID = OperationID
--from	Operations
--where	ServiceName = @ServiceName
--and	OperationName = @OperationName

--print 'Operation: ' + @ServiceName + ' - ' + @OperationName

--if @OperationID is null begin
--	print '  Insert Operation: ' + @ServiceName + ' - ' + @OperationName
--	insert into Operations (ServiceName, OperationName) values (@ServiceName, @OperationName)
--	set @OperationID = scope_identity()
--end

--create table #roles (RoleID int null, IsAllowed bit not null)
--insert into #roles values (@RoleID1, 1)
--insert into #roles values (@RoleID2, 1)
--insert into #roles values (@RoleID3, 1)
--insert into #roles values (@RoleID4, 1)
--insert into #roles values (@RoleID5, 1)

--declare c cursor local static for
--	select	RoleID,
--		IsAllowed
--	from	#roles
--	where	RoleID is not null
--open c
--fetch next from c into @RoleID, @IsAllowed
--while @@fetch_status = 0 begin
--	if not exists (select 1 from OperationAuthorizations where OperationID = @OperationID and RoleID = @RoleID) begin
--		print '  Insert OperationAuthorizations: ' + @ServiceName + ' - ' + @OperationName + ' - ' + cast(@RoleID as varchar)
--		insert into OperationAuthorizations (OperationID, RoleID, IsAllowed) values (@OperationID, @RoleID, @IsAllowed)
--	end
--	else begin
--		update OperationAuthorizations set
--			IsAllowed = @IsAllowed
--		where OperationID = @OperationID 
--		and RoleID = @RoleID
--		and IsAllowed <> @IsAllowed
		
--		if @@rowcount > 0
--			print '  Update OperationAuthorizations: ' + @ServiceName + ' - ' + @OperationName + ' - ' + cast(@RoleID as varchar)
--	end
--	fetch next from c into @RoleID, @IsAllowed
--end
--close c
--deallocate c

--drop table #roles

--print ''
--set nocount off
--go

--commit
