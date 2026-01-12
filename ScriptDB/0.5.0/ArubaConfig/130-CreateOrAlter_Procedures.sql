--AddOrUpdateOperation Procedure
--IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'AddOrUpdateOperation')
--	EXEC('CREATE PROCEDURE dbo.AddOrUpdateOperation as set nocount on;')
--GO

--ALTER PROCEDURE [dbo].[AddOrUpdateOperation]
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
--GO

--IsOperationAuthorized Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsOperationAuthorized')
	EXEC('CREATE PROCEDURE dbo.IsOperationAuthorized as set nocount on;')
GO

ALTER PROCEDURE [dbo].[IsOperationAuthorized]
	@ServiceName VARCHAR(64),
	@OperationName VARCHAR(64),
	@RoleID INT
AS
BEGIN

SELECT CAST(
   CASE WHEN EXISTS(
       SELECT * 
       FROM [dbo].[OperationAuthorizations_OLD] AS auth 
       INNER JOIN [dbo].[Operations_OLD] AS operations ON auth.OperationID = operations.OperationID
       WHERE [RoleID] = @RoleID AND [IsAllowed] = 1 AND @ServiceName = operations.ServiceName AND @OperationName = operations.OperationName
   )
       THEN 1 
   ELSE 0 
   END 
AS BIT)

END
GO


--IsOperationAuthorized Procedure
IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSsoDestination')
	EXEC('CREATE PROCEDURE dbo.GetSsoDestination as set nocount on;')
GO

ALTER procedure [dbo].[GetSsoDestination]
	@CompanyCode varchar(50),
	@BrandCode varchar(50),
	@ServiceName varchar(255)
as
Begin

	select	top 1 DestinationHttpMethod, DestinationUrl,RequiredBrandCodes,RequiredSubjectTypes,RequiredRoles
	from	SSODestinationServices
	where	ServiceName=@ServiceName
	and	(CompanyCode is null or CompanyCode = @CompanyCode)
	and	(BrandCode is null or BrandCode = @BrandCode)
	order by case when CompanyCode is not null then 0 else 1 end,
		 case when BrandCode is not null then 0 else 1 end	
end
GO
