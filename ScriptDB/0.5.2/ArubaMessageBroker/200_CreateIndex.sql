use ArubaMessageBroker
go

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[MessageQueue]') AND name = N'IX_MessageQueue_ParentMessageID') begin
	CREATE NONCLUSTERED INDEX [IX_MessageQueue_ParentMessageID] ON [dbo].[MessageQueue] ([ParentMessageID] ASC )
end
go
