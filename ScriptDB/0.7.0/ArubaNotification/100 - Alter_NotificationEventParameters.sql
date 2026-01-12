use ArubaNotification
go

BEGIN TRANSACTION
GO
ALTER TABLE dbo.NotificationEventParameters
	DROP CONSTRAINT PK_NotificationEventParameters
GO
ALTER TABLE dbo.NotificationEventParameters ADD CONSTRAINT
	PK_NotificationEventParameters PRIMARY KEY CLUSTERED 
	(
	NotificationEventID,
	ParameterName
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

GO
ALTER TABLE dbo.NotificationEventParameters SET (LOCK_ESCALATION = TABLE)
GO

ALTER TABLE NotificationEventParameters alter column ParameterValue nvarchar(max) null
go

COMMIT
