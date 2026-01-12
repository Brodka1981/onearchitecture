USE [ArubaNotification]
GO

if not exists( SELECT 1 FROM sys.indexes WHERE name='IDX_NOTEV_1' AND object_id = OBJECT_ID('NotificationEvent'))
begin

	CREATE NONCLUSTERED INDEX [IDX_NOTEV_1] ON [dbo].[NotificationEvent]
	(
		[NotificationID] ASC,
		[UniqueContextCode] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

end
go

if not exists( SELECT 1 FROM sys.indexes WHERE name='IDX_NOT_1' AND object_id = OBJECT_ID('Notification'))
begin

	CREATE NONCLUSTERED INDEX [IDX_NOT_1] ON [dbo].[Notification]
	(
		[NotificationTypeID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

end
go





