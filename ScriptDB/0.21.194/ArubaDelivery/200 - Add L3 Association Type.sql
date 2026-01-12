USE [ArubaDelivery]
GO

declare @SpidL3TypeId int
declare @SpidL3TypeCode nvarchar(50)
declare @SpidL3TypeDesc nvarchar(150)

set @SpidL3TypeId = 1
set @SpidL3TypeCode = 'SPID_L3_ASSOCIATION'
set @SpidL3TypeDesc = 'SPID L3 association'
if not exists (select 1 from [dbo].[SpidL3Types] WHERE [Code] = @SpidL3TypeCode)
begin
 
    insert into [dbo].[SpidL3Types]
        (Id,Code,Description)
    values
        (@SpidL3TypeId,@SpidL3TypeCode,@SpidL3TypeDesc)
 
end


GO