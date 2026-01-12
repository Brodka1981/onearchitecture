use ArubaWebApiLog
go

declare @base_object_name as sysname = (select base_object_name from sys.synonyms where name = 'WebApiLog')

exec ('if not exists(select 1 from sys.columns where name = ''AuthCacheUsed'' and object_id = object_id(''' + @base_object_name + '''))
alter table ' + @base_object_name + ' add AuthCacheUsed bit null')
go

