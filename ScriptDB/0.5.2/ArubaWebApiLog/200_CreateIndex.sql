use ArubaWebApiLog
go

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WebApiLog]') AND name = N'IX_WebApiLog') begin
	CREATE NONCLUSTERED INDEX [IX_WebApiLog] ON [dbo].[WebApiLog] ([Response_MessageId] ASC )
end
go
