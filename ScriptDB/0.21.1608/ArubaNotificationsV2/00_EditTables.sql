USE [ArubaNotificationV2]
GO

/*
NotificationEventParameters
NotificationEventsSnapshot
DELIVERYDATA
NotificationEvents
TemporaryAttachments
*/



PRINT 'Edit tables for NotificationEventID'

declare @TransactionName nvarchar(100) = 'NotificationEventID_toLong' ;
declare @RetErrorMsg	nvarchar(1000) ; 

begin transaction @TransactionName
begin try

	---------------- TRY -------------------
	-- ******************  DROP CONSTRAINT  ***********************
	-- NotificationEventParameters
	IF OBJECT_ID('PK_NotificationEventParameters') is not null
		ALTER TABLE NotificationEventParameters DROP CONSTRAINT [PK_NotificationEventParameters];
	IF OBJECT_ID('FK_NotificationEventParameters_NotificationEvents') is not null
		ALTER TABLE NotificationEventParameters DROP CONSTRAINT [FK_NotificationEventParameters_NotificationEvents];
	IF exists (SELECT 1 FROM sys.indexes WHERE name='ix_NotificationEventParameters_NotificationEventID' AND object_id = OBJECT_ID('NotificationEventParameters'))
	BEGIN 
		DROP INDEX [ix_NotificationEventParameters_NotificationEventID] ON [dbo].[NotificationEventParameters]
	END
	-- NotificationEventsSnapshot
	IF OBJECT_ID('PK_DeliveryDataSnapshot') is not null
		ALTER TABLE NotificationEventsSnapshot DROP CONSTRAINT [PK_DeliveryDataSnapshot];

	-- DELIVERYDATA
	IF OBJECT_ID('FK_DeliveryData_NotificationEvents') is not null
		ALTER TABLE DELIVERYDATA DROP CONSTRAINT [FK_DeliveryData_NotificationEvents];
	IF exists (SELECT 1 FROM sys.indexes WHERE name='ix_DeliveryData_NotificationEventID' AND object_id = OBJECT_ID('DeliveryData'))
	BEGIN 
		DROP INDEX [ix_DeliveryData_NotificationEventID] ON [dbo].[DeliveryData]
	END
	
	PRINT 'Constraints dropped'
	-- [TemporaryAttachments]
	-- no constraint in this table
	-- *************** recreate primary key  ******************

	IF OBJECT_ID('PK_NotificationEvents') is not null
		ALTER TABLE [NotificationEvents] DROP CONSTRAINT [PK_NotificationEvents];     
	ALTER TABLE [NotificationEvents] alter column [NotificationEventID] bigint not null
	ALTER TABLE [NotificationEvents] ADD CONSTRAINT [PK_NotificationEvents] PRIMARY KEY CLUSTERED ([NotificationEventID])
	 
	PRINT 'NotificationEventID edited'
	-- ************** ADD CONSTRAINT**********
	-- NotificationEventParameters
	ALTER TABLE NotificationEventParameters ALTER COLUMN NotificationEventID BIGINT NOT NULL
	ALTER TABLE NotificationEventParameters ADD CONSTRAINT [PK_NotificationEventParameters] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC,[ParameterName] ASC)
	ALTER TABLE NotificationEventParameters ADD CONSTRAINT [FK_NotificationEventParameters_NotificationEvents] FOREIGN KEY([NotificationEventID])
	REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
	ON DELETE CASCADE
	
	CREATE NONCLUSTERED INDEX [ix_NotificationEventParameters_NotificationEventID] ON [dbo].[NotificationEventParameters]
	(
		[NotificationEventID] ASC
	)
	INCLUDE([ParameterName],[ParameterValue],[ParameterTypeID],[ToObfuscate],[CreatedOnUtc],[CreatedBy]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = ON, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = ON, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	
	-- [NotificationEventsSnapshot]
	ALTER TABLE [NotificationEventsSnapshot] ALTER COLUMN NotificationEventID BIGINT NOT NULL
	ALTER TABLE [NotificationEventsSnapshot] ADD CONSTRAINT [PK_DeliveryDataSnapshot] PRIMARY KEY CLUSTERED ([NotificationEventID] ASC)

	-- DELIVERYDATA
	ALTER TABLE DELIVERYDATA ALTER COLUMN [NotificationEventID] BIGINT NOT NULL
	ALTER TABLE DELIVERYDATA ADD CONSTRAINT [FK_DeliveryData_NotificationEvents] FOREIGN KEY([NotificationEventID])
	REFERENCES [dbo].[NotificationEvents] ([NotificationEventID])
	ON DELETE CASCADE
	

	CREATE NONCLUSTERED INDEX [ix_DeliveryData_NotificationEventID] ON [dbo].[DeliveryData]
	(
		[NotificationEventID] ASC
	)
	INCLUDE([DeliveryDataID],[StatusID],[ChannelID],[FormatID],[LanguageID],[Error],[ParentMessageID],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[CertificationTypeID],[Sender],[Recipient],[TemplatedTitle],[TemplatedContent],[Attachments],[Retries]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = ON, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = ON, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	

	-- [TemporaryAttachments]
	ALTER TABLE TemporaryAttachments ALTER COLUMN [NotificationEventID] BIGINT NULL
	PRINT 'Constraints re-added'
---------------- END TRY -------------------
commit transaction @TransactionName ;
END TRY
BEGIN CATCH 
	ROLLBACK TRANSACTION @TransactionName
	SET @RetErrorMsg = ' > ' + ERROR_MESSAGE()
	print @RetErrorMsg
END CATCH 

PRINT 'End notification scripts.'
GO