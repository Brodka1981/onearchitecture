SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddOperation')
    DROP PROCEDURE dbo.[AddOperation]
GO

CREATE PROCEDURE [dbo].[AddOperation]
 
	@ServiceName varchar(64),
	@OperationName varchar(64),	
	@PermissionID1 int = null,
	@PermissionID2 int = null,
	@PermissionID3 int = null,
	@PermissionID4 int = null,
	@PermissionID5 int = null


AS
	set nocount on

	declare @OperationID int,
	@PermissionID int
	

	select	@OperationID = OperationID
	from	Operations
	where	ServiceName = @ServiceName
	and	OperationName = @OperationName

	print 'Operation: ' + @ServiceName + ' - ' + @OperationName

	if @OperationID is null begin
		print '  Insert Operation: ' + @ServiceName + ' - ' + @OperationName
		insert into Operations (ServiceName, OperationName) values (@ServiceName, @OperationName)
		set @OperationID = scope_identity()
	end

	create table #permissions (PermissionID int null)

	insert into #permissions values (@PermissionID1)
	insert into #permissions values (@PermissionID2)
	insert into #permissions values (@PermissionID3)
	insert into #permissions values (@PermissionID4)
	insert into #permissions values (@PermissionID5)
	

	declare c cursor local static for
		select	PermissionID			
		from	#permissions
		where	PermissionID is not null
	open c

	fetch next from c into @PermissionID
	while @@fetch_status = 0 
	begin
	 
		begin
			if not exists (select 1 from OperationPermissions where OperationID = @OperationID and PermissionID = @PermissionID) 
			begin
				print '  Insert OperationPermissions: ' + @ServiceName + ' - ' + @OperationName + ' - ' + cast(@PermissionID as varchar)
				insert into OperationPermissions (OperationID, PermissionID) values (@OperationID, @PermissionID)
			end
		

		end
	
		fetch next from c into @PermissionID
	end

	close c
	deallocate c
	drop table #permissions
	print ''
	set nocount off

GO
COMMIT
GO
