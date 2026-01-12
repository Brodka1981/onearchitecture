SET XACT_ABORT ON
BEGIN TRANSACTION


/*
------------ Script ReplyTo------------ 

Update table DeliveryData : Added column ReplyTo

UPDATE STORED PROCEDURE:
- 1 USP_Notifications_GetSendingDeliveryData 
- 2 USP_Notifications_PeekDeliveryDataFromSnapshot
- 3 USP_Notifications_SendNotification ( common scripts )


------------ SCRIPT QUEUE ------------ 
- Create Queue table
- Update Notifications table: Add QueueID column
- Update NotificationEvents table: Add QueueID column

- Insert data in Queue table
- Update Notifications table : Fill QueueID column
- Update NotificationEvents table : Fill QueueID column

CREATE STORED PROCEDURE:
- USP_Notifications_GetQueuesBase
- USP_Notifications_GetQueues
- USP_Notifications_PutNotificationQueue
- USP_Notifications_GetQueueNotifications

 
UPDATE STORED PROCEDURE:

- USP_Notifications_SendNotification ( common scripts )
- USP_Notifications_PutNotification  ( common scripts )
- USP_Notifications_GetNotification
- USP_Notifications_GetNotifications
- USP_Notifications_PeekDeliveryDataToBeQueued
- USP_Notifications_PeekNotificationEventsFromSnapshot
- USP_Notifications_PostNotification ( common scripts )


------------ SCRIPT REVISIONE MITTENTE (Service type section) ------------ 

CREATE TABLE 
- ServiceTypeProviderSenders

CREATE STORED PROCEDURE: 
- USP_Notifications_GetServiceTypeProviderSenders

UPDATE STORED PROCEDURE:
- USP_Notifications_GetNotificationSenders
- USP_Notifications_PutScopedServiceType
- USP_Notifications_PutServiceType
- USP_Notifications_PostServiceType


------------ SCRIPT REVISIONE MITTENTE (Notification section ) ------------ 
SCRIPT REVISIONE MITTENTE:
- ADD LanguageID in NotificationSenders and in UK_NotificationSenders Contraint

UPDATE STORED PROCEDURE:
- USP_Notifications_GetNotificationSenders
- USP_Notifications_PostNotification ( common scripts )
- USP_Notifications_PutNotification  ( common scripts )
- USP_Notifications_SendNotification ( common scripts )


------------ COMMON SCRIPTS (QUEUE, REPLYTO, REVISIONE MITTENTE) ------------ 
- USP_Notifications_SendNotification
- USP_Notifications_PostNotification
- USP_Notifications_PutNotification


------------ FIX OLD IDENTITY on QueueID  ------------ 
*/


-------------------------------------- Update table DeliveryData : Added column ReplyTo ----------------------------------------------------------------------------------------------------------------------------------------------------------
IF NOT EXISTS(
   SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
   WHERE TABLE_NAME = 'DeliveryData' AND COLUMN_NAME = 'ReplyTo'
)
BEGIN
   ALTER TABLE [dbo].[DeliveryData]
      ADD[ReplyTo] NVARCHAR (100) COLLATE Latin1_General_CI_AS NULL
END
GO

-------------------------------------- USP_Notifications_GetSendingDeliveryData ------------------------------------------------------------------------------------------------------------------
ALTER PROCEDURE [dbo].[USP_Notifications_GetSendingDeliveryData] @DeliveryDataID INT
AS
BEGIN
   SELECT d.[DeliveryDataID],
          d.[NotificationEventID],
          d.[StatusID],
          d.[ChannelID],
          d.[CertificationTypeID],
          d.[FormatID],
          d.[LanguageID],
          e.[LanguageIsoCode],
          d.[Sender],
          d.[Recipient],
          d.[NotRenderedTemplatedTitle],
          d.[NotRenderedTemplatedContent],
          d.[BaseTemplatedContent],
          d.[Attachments],
          d.[Retries],
          e.[MaxRetries],
          d.[ParentMessageID],
          d.[Error],
          d.[ReplyTo]
   FROM [DeliveryData] d WITH (NOLOCK)
        INNER JOIN [NotificationEvents] e WITH (NOLOCK)
           ON e.[NotificationEventID] = d.[NotificationEventID]
   WHERE d.[DeliveryDataID] = @DeliveryDataID
END
GO

-------------------------------------- USP_Notifications_PeekDeliveryDataFromSnapshot ------------------------------------------------------------------------------------------------------------------
	
ALTER PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataFromSnapshot] @Limit INT
AS
BEGIN
   SELECT d.[DeliveryDataID],
          d.[NotificationEventID],
          d.[StatusID],
          d.[ChannelID],
          d.[CertificationTypeID],
          d.[FormatID],
          d.[LanguageID],
          d.[Sender],
          d.[Recipient],
          d.[TemplatedTitle],
          d.[TemplatedContent],
          d.[Attachments],
          d.[Retries],
          d.[ParentMessageID],
          d.[Error],
          d.[CreatedOnUtc],
          d.[CreatedBy],
          d.[ModifiedOnUtc],
          d.[ModifiedBy],
          d.[ReplyTo]
   FROM [DeliveryData] d
   WHERE d.[NotificationEventID] IN
            (SELECT TOP (@Limit) [NotificationEventID]
             FROM [NotificationEventsSnapshot]
             ORDER BY [NotificationEventID])
END
GO

	--------------------------------------- Create Queue table---------------------------------------
	PRINT 'Updating to manage Queue table';

	IF (EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_NAME = 'Queue'))
	BEGIN
		PRINT ' - Queue table already exists'
	END
	ELSE
	BEGIN
		PRINT ' - Creating Queue table'
		CREATE TABLE [dbo].[Queue] (
			[QueueID] INT PRIMARY KEY,
			[Description] VARCHAR(255) NOT NULL,
			[QueueName] VARCHAR(255) NOT NULL,
			[CreatedOnUtc] DATETIME NOT NULL,
			[CreatedBy] NVARCHAR(255) NOT NULL,
			[ModifiedOnUtc] DATETIME,
			[ModifiedBy] NVARCHAR(255)
		);
	END
		
			
	--------------------------------------- Update Notifications table: Add QueueID column ---------------------------------------
	
	
	IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'QueueID' AND Object_ID = Object_ID(N'dbo.NOTIFICATIONS'))
	BEGIN
		PRINT 'ADD QUEUEID COLUMN FROM NOTIFICATIONS'
		ALTER TABLE [NOTIFICATIONS] ADD [QueueID] INT NULL DEFAULT 2;
		ALTER TABLE [NOTIFICATIONS] ADD CONSTRAINT [FK_Notifications_Queue] FOREIGN KEY([QueueID]) REFERENCES [dbo].[Queue] ([QueueID])
	
	END
	ELSE
	BEGIN
		PRINT 'QUEUEID COLUMN ALREADY ADDED IN NOTIFICATIONS'
	END
	
	
	--------------------------------------- Update NotificationEvents table: Add QueueID column ---------------------------------------
	
	IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'QueueID' AND Object_ID = Object_ID(N'dbo.NOTIFICATIONEVENTS'))
	BEGIN
	PRINT 'ADD QUEUEID COLUMN FROM NOTIFICATIONEVENTS'
		ALTER TABLE [NOTIFICATIONEVENTS] ADD [QueueID] INT NULL DEFAULT 2;
		ALTER TABLE [NOTIFICATIONEVENTS] ADD CONSTRAINT [FK_NotificationEvents_Queue] FOREIGN KEY([QueueID]) REFERENCES [dbo].[Queue] ([QueueID])
		
	END
	ELSE
	BEGIN
		PRINT 'QUEUEID COLUMN ALREADY ADDED IN NOTIFICATIONEVENTS'
	END;
GO


--------------------------------------- Insert data in Queue table ---------------------------------------

	IF NOT EXISTS(SELECT * FROM [QUEUE])
	BEGIN 
		PRINT 'INSERT DATA QUEUE'
		DECLARE  @Now DATETIME = GETDATE();
		INSERT INTO [dbo].[Queue]
				   ([QueueID]
				   ,[Description]
				   ,[QueueName]
				   ,[CreatedOnUtc]
				   ,[CreatedBy]
				   ,[ModifiedOnUtc]
				   ,[ModifiedBy])
			 VALUES
					 (1,'CODA 1','NotificationsHighAsync',@Now,'Notification_REV19',NULL,NULL)
					,(2,'CODA 2','NotificationsMediumAsync',@Now,'Notification_REV19',NULL,NULL)
					,(3,'CODA 3' ,'NotificationsLowAsync' ,@Now ,'Notification_REV19' ,NULL,NULL)
	END
	ELSE
	BEGIN
		PRINT 'QUEUE DATA ALREADY INSERTED'
	END

--------------------------------------- Update Notifications table : Fill QueueID column---------------------------------------

	IF (SELECT object_definition(default_object_id) AS definition FROM   sys.columns WHERE  name ='QueueID' AND object_id = object_id('dbo.NOTIFICATIONS')) IS NULL
	BEGIN
			ALTER TABLE [NOTIFICATIONS] ALTER COLUMN [QueueID] INT NULL
			ALTER TABLE [NOTIFICATIONS]  ADD DEFAULT 2  FOR [QueueID];
	END

	IF EXISTS (SELECT * FROM sys.columns WHERE Name = N'QueueID' AND Object_ID = Object_ID(N'dbo.NOTIFICATIONS'))
	BEGIN
		PRINT 'ADD QUEUEID VALUE BASED ON PRIORITY'
		
		UPDATE [NOTIFICATIONS] SET [QueueID] = 1 WHERE PRIORITY = 3
		UPDATE [NOTIFICATIONS] SET [QueueID] = 2 WHERE PRIORITY = 2
		UPDATE [NOTIFICATIONS] SET [QueueID] = 3 WHERE PRIORITY = 1
	END
	ELSE
	BEGIN
		PRINT 'QueueID column does not exist on Notifications table'
		RETURN;
	END
	
	
--------------------------------------- Update NotificationEvents table : Fill QueueID column ---------------------------------------

	IF (SELECT object_definition(default_object_id) AS definition FROM   sys.columns WHERE  name ='QueueID' AND object_id = object_id('dbo.NOTIFICATIONEVENTS')) IS NULL
	BEGIN
			ALTER TABLE [NOTIFICATIONEVENTS] ALTER COLUMN [QueueID] INT NULL
			ALTER TABLE [NOTIFICATIONEVENTS]  ADD DEFAULT 2  FOR [QueueID];
	END
	IF EXISTS (SELECT * FROM sys.columns WHERE Name = N'QueueID' AND Object_ID = Object_ID(N'dbo.NOTIFICATIONEVENTS'))
	BEGIN
		PRINT 'ADD QUEUEID VALUE BASED ON PRIORITY'
		UPDATE [NOTIFICATIONEVENTS] SET [QueueID] = 1 WHERE PRIORITY = 3 
		UPDATE [NOTIFICATIONEVENTS] SET [QueueID] = 2 WHERE PRIORITY = 2 
		UPDATE [NOTIFICATIONEVENTS] SET [QueueID] = 3 WHERE PRIORITY = 1 
	
	END
	ELSE
	BEGIN
		PRINT 'QueueID column does not exist on Notificationevents table'
		RETURN;
	END
	GO
	
------------------------------------------------------------------------ CREATE STORED PROCEDURE: ------------------------------------------------------------------------

--------------------------------------- USP_Notifications_GetQueuesBase ---------------------------------------

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetQueuesBase')
	DROP PROCEDURE [dbo].[USP_Notifications_GetQueuesBase]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetQueuesBase]	
AS
BEGIN

	SELECT [QueueID]
      ,[Description]
      ,[QueueName]
      ,[CreatedOnUtc]
      ,[CreatedBy]
      ,[ModifiedOnUtc]
      ,[ModifiedBy]
	FROM [dbo].[Queue]

END
GO


---------------------------------------  USP_Notifications_GetQueues ---------------------------------------

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetQueues')
	DROP PROCEDURE [dbo].[USP_Notifications_GetQueues]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetQueues]	
	@Contains NVARCHAR(MAX) = NULL,
	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[QueueID] INT  NOT NULL,
		[Description] VARCHAR(255),
		[QueueName] VARCHAR(255) NOT NULL,
		[CreatedOnUtc] DATETIME NOT NULL,
		[CreatedBy] NVARCHAR(255) NOT NULL,
		[ModifiedOnUtc] DATETIME NULL,
		[ModifiedBy] NVARCHAR(255) NULL
	);
	
	
	
	INSERT INTO @temp([QueueID],[Description],[QueueName],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[RowNum])
		SELECT 
			[QueueID],
		    [Description],
		    [QueueName],
		    [CreatedOnUtc],
		    [CreatedBy],
		    [ModifiedOnUtc], 
		    [ModifiedBy],
			ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'QueueID'			AND @SortMode = 'ASC' THEN [QueueID]		 	END ASC,
			CASE WHEN @SortBy = 'Description'		AND @SortMode = 'ASC' THEN [Description]	 	END ASC,
			CASE WHEN @SortBy = 'QueueName'			AND @SortMode = 'ASC' THEN [QueueName]		 	END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'ASC' THEN [CreatedOnUtc]		END ASC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'ASC' THEN [CreatedBy]			END ASC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'ASC' THEN [CreatedOnUtc]		END ASC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'ASC' THEN [CreatedBy]			END ASC,
			
			CASE WHEN @SortBy = 'QueueID'			AND @SortMode = 'DESC' THEN [QueueID]		 	END DESC,
			CASE WHEN @SortBy = 'Description'		AND @SortMode = 'DESC' THEN [Description]	 	END DESC,
			CASE WHEN @SortBy = 'QueueName'			AND @SortMode = 'DESC' THEN [QueueName]		 	END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'DESC' THEN [CreatedOnUtc]		END DESC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'DESC' THEN [CreatedBy]			END DESC,
			CASE WHEN @SortBy = 'CreatedOnUtc'		AND @SortMode = 'DESC' THEN [CreatedOnUtc]		END DESC,
			CASE WHEN @SortBy = 'CreatedBy'			AND @SortMode = 'DESC' THEN [CreatedBy]			END DESC
			
				) AS RowNum 
			FROM [Queue]
			WHERE 
				(@Contains IS NULL OR [QueueName] LIKE '%' + @Contains + '%' OR [Description] LIKE '%' + @Contains + '%')
				
			
			
	SELECT [QueueID],[Description],[QueueName],[Connected],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy] 
	FROM (
		SELECT 
			t.[QueueID],
			t.[Description],
			t.[QueueName],
			COUNT(t.QueueID) as [Connected], -- notifications connected
			t.[CreatedOnUtc],
			t.[CreatedBy],
			t.[ModifiedOnUtc],
			t.[ModifiedBy],
			t.RowNum
			FROM @temp	t
		INNER JOIN [Notifications] n
		ON t.[QueueID] = n.[QueueID]
		GROUP BY t.[QueueID],t.[Description],t.[QueueName],t.[CreatedOnUtc],t.[CreatedBy],t.[ModifiedOnUtc],t.[ModifiedBy],t.RowNum
		) AS res
		WHERE (@CurrentPage IS NULL OR (res.RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (res.RowNum <= ((@CurrentPage) * @PageSize)))
		
		SELECT @TotRec = COUNT(*) FROM @temp;
			
END
GO


--------------------------------------- USP_Notifications_PutNotificationQueue ---------------------------------------

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_PutNotificationQueue')
	DROP PROCEDURE [dbo].[USP_Notifications_PutNotificationQueue]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_PutNotificationQueue]
	@NotificationID INT,
	@QueueID INT,
	@UserName NVARCHAR(50)
AS
BEGIN

	IF NOT EXISTS (SELECT [QueueID] FROM [Queue] WHERE [QueueID] = @QueueID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_QUEUE|Queue does not exist.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS (SELECT [NotificationID] FROM [NOTIFICATIONS] WHERE [NotificationID] = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

-------------------------------- START RETRO-COMPATIBILITY ---------------------------
	DECLARE @Priority INT = 0;
	
	IF(@QueueID = 1)
				SET @Priority = 3
	IF(@QueueID = 2)
		SET @Priority = 2
	IF(@QueueID = 3)
		SET @Priority = 1
--------------------------------  END RETRO-COMPATIBILITY  ---------------------------

	UPDATE   [Notifications]
	   SET   [QueueID] = @QueueID
		   , [Priority] = @Priority
		   , [ModifiedBy] = @UserName
		   , [ModifiedOnUtc] = GETUTCDATE()
	 WHERE   [NotificationID] = @NotificationID

END
GO


--------------------------------------- USP_Notifications_GetQueueNotifications ---------------------------------------

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetQueueNotifications')
	DROP PROCEDURE [dbo].[USP_Notifications_GetQueueNotifications]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetQueueNotifications]
	@QueueID INT,
	@Contains NVARCHAR(MAX) = NULL,
	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	IF NOT EXISTS(SELECT * FROM [Queue] WHERE [QueueID] = @QueueID)
		BEGIN
			RAISERROR('"VLD_NOTIFICATION_NON_EXISTING_QUEUE"|Queue does not exist.', 16, 1);
			RETURN;
		END
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[NotificationID] INT  NOT NULL,
			[NotificationTypeCode] VARCHAR(255),
			[ServiceTypeID] INT  NOT NULL,
			[ServiceTypeCode] VARCHAR(255)
		);

		INSERT INTO @temp([NotificationID],[NotificationTypeCode],[ServiceTypeID],[ServiceTypeCode],[RowNum])
		SELECT 
			n.[NotificationID],
			nt.[NotificationTypeCode],
			n.[ServiceTypeID],
			s.[ServiceTypeCode],
			ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'ASC' THEN [NotificationTypeCode]	END ASC,
			CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'ASC' THEN [ServiceTypeCode]		END ASC,
			
			CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'DESC' THEN [NotificationTypeCode]	END DESC,
			CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'DESC' THEN [ServiceTypeCode]		END DESC
				) AS RowNum 
			FROM [Notifications] n
			INNER JOIN [NotificationTypes] nt
			ON n.[NotificationTypeID] = nt.[NotificationTypeID]
			INNER JOIN [ServiceTypes] s
			ON n.[ServiceTypeID] = s.[ServiceTypeID]
			INNER JOIN [Queue] q
			ON n.QueueID = q.QueueID
			WHERE 
				(q.QueueID = @QueueID) AND (@Contains IS NULL OR [NotificationTypeCode] LIKE '%' + @Contains + '%' OR [ServiceTypeCode] LIKE '%' + @Contains + '%')
				
			
			
	SELECT res.[NotificationID], res.[NotificationTypeCode], res.[ServiceTypeID], res.[ServiceTypeCode] FROM @temp res
		WHERE (@CurrentPage IS NULL OR (res.RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (res.RowNum <= ((@CurrentPage) * @PageSize)))
		
		SELECT @TotRec = COUNT(*) FROM @temp;


END
GO

--------------------------------------  USP_Notifications_GetNotification ------------------------------------------------------------------------------------------------------------------

ALTER PROCEDURE [dbo].[USP_Notifications_GetNotification]
	@NotificationID INT = NULL,
	@ServiceTypeCode VARCHAR(50) = NULL,
	@NotificationTypeCode VARCHAR(50) = NULL,
	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @Allowed BIT = 0
	DECLARE @ServiceTypeID INT = NULL

	IF (@NotificationID IS NOT NULL)
	BEGIN
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID
	END
	ELSE
	BEGIN
		SELECT    @NotificationID = n.[NotificationID]
			  ,   @ServiceTypeID = n.[ServiceTypeID]
		  FROM    [Notifications] n
	INNER JOIN    [ServiceTypes] st
			ON st.[ServiceTypeID] = n.[ServiceTypeID]
	INNER JOIN    [NotificationTypes] nt
			ON nt.[NotificationTypeID] = n.[NotificationTypeID]
		 WHERE st.[ServiceTypeCode] = @ServiceTypeCode
		   AND nt.[NotificationTypeCode] = @NotificationTypeCode
	END

	IF(@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF EXISTS(SELECT * FROM [ServiceTypeUsers] WHERE [Username] = @Username AND [ServiceTypeID] = @ServiceTypeID)
	BEGIN
		SET @Allowed = 1
	END

	IF(@CheckScope = 1 AND @Allowed = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE|Service type not allowed for current user.', 16, 1)
		RETURN 0;
	END


	SELECT  n.[NotificationID]
		  , n.[ServiceTypeID]
		  ,st.[ServiceTypeCode]
		  , n.[NotificationTypeID]
		  ,nt.[NotificationTypeCode]
		  , n.[Description]
		  , n.[Priority]
		  , n.[QueueID]
		  , q.[Description] as QueueDescription
		  , n.[MaxRetries]
		  , n.[CertificationTypeID]
		  ,   [dbo].[FN_Notifications_GetActiveReleasesXML]([st].[ServiceTypeCode], [nt].[NotificationTypeCode]) As [ActiveReleases]
		  , n.[CreatedOnUtc]
		  , n.[CreatedBy]
		  , n.[ModifiedOnUtc]
		  , n.[ModifiedBy]
		  ,   @Allowed As [Allowed]
	  FROM    [Notifications] n
INNER JOIN    [ServiceTypes] st
		ON st.[ServiceTypeID] = n.[ServiceTypeID]
INNER JOIN    [NotificationTypes] nt
		ON nt.[NotificationTypeID] = n.[NotificationTypeID]
INNER JOIN	  [Queue] q
		ON	n.[QueueID] = q.[QueueID] 
	 WHERE  n.[NotificationID] = @NotificationID

END
GO



-------------------------------------- USP_Notifications_GetNotifications ------------------------------------------------------------------------------------------------------------------


ALTER PROCEDURE [dbo].[USP_Notifications_GetNotifications]
	@ServiceTypeID INT = NULL,
	@NotificationTypeID INT = NULL,
	@Contains NVARCHAR(MAX) = NULL,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[NotificationID] INT NOT NULL,
		[ServiceTypeID] INT NOT NULL,
		[ServiceTypeCode] NVARCHAR(50) NOT NULL,
		[NotificationTypeID] INT NOT NULL,
		[NotificationTypeCode] NVARCHAR(50) NOT NULL,
		[Description] NVARCHAR(255) NOT NULL,
		[Priority] INT NOT NULL,
		[QueueID] INT NOT NULL,
		[MaxRetries] INT NOT NULL,
		[CertificationTypeID] INT NOT NULL,
		[ActiveReleases] XML,
		[CreatedOnUtc] DATETIME NOT NULL,
		[CreatedBy] NVARCHAR(50) NOT NULL,
		[ModifiedOnUtc] DATETIME NULL,
		[ModifiedBy] NVARCHAR(50) NULL
	)

	INSERT INTO @temp ([NotificationID],[ServiceTypeID],[ServiceTypeCode],[NotificationTypeID],[NotificationTypeCode],[Description],[QueueID],[Priority],[MaxRetries],[CertificationTypeID],[ActiveReleases],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[RowNum])
	  SELECT  n.[NotificationID]
			, n.[ServiceTypeID]
			,st.[ServiceTypeCode]
			, n.[NotificationTypeID]
			,nt.[NotificationTypeCode]
			, n.[Description]
			, n.[Priority]
			, n.[QueueID]
			, n.[MaxRetries]
			, n.[CertificationTypeID]
		    ,   [dbo].[FN_Notifications_GetActiveReleasesXML]([st].[ServiceTypeCode], [nt].[NotificationTypeCode]) As [ActiveReleases]
			, n.[CreatedOnUtc]
			, n.[CreatedBy]
			, n.[ModifiedOnUtc]
			, n.[ModifiedBy]
			,   ROW_NUMBER() OVER (ORDER BY
					CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'ASC' THEN [n].[NotificationID]			 END ASC,
					CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'ASC' THEN [n].[ServiceTypeID]			 END ASC,
					CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'ASC' THEN [st].[ServiceTypeCode]		 END ASC,
					CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'ASC' THEN [n].[NotificationTypeID]		 END ASC,
					CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'ASC' THEN [nt].[NotificationTypeCode]	 END ASC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'ASC' THEN [n].[Description]			 END ASC,
					CASE WHEN @SortBy = 'Priority'				AND @SortMode = 'ASC' THEN [n].[Priority]				 END ASC,
					CASE WHEN @SortBy = 'QueueID'				AND @SortMode = 'ASC' THEN [n].[QueueID]				 END ASC,
					CASE WHEN @SortBy = 'MaxRetries'			AND @SortMode = 'ASC' THEN [n].[MaxRetries]				 END ASC,
					CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'ASC' THEN [n].[CertificationTypeID]	 END ASC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'ASC' THEN [n].[CreatedOnUtc]			 END ASC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'ASC' THEN [n].[CreatedBy]				 END ASC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'ASC' THEN [n].[ModifiedOnUtc]			 END ASC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'ASC' THEN [n].[ModifiedBy]				 END ASC,

					CASE WHEN @SortBy = 'NotificationID'		AND @SortMode = 'DESC' THEN [n].[NotificationID]		 END DESC,
					CASE WHEN @SortBy = 'ServiceTypeID'			AND @SortMode = 'DESC' THEN [n].[ServiceTypeID]			 END DESC,
					CASE WHEN @SortBy = 'ServiceTypeCode'		AND @SortMode = 'DESC' THEN [st].[ServiceTypeCode]		 END DESC,
					CASE WHEN @SortBy = 'NotificationTypeID'	AND @SortMode = 'DESC' THEN [n].[NotificationTypeID]	 END DESC,
					CASE WHEN @SortBy = 'NotificationTypeCode'	AND @SortMode = 'DESC' THEN [nt].[NotificationTypeCode]	 END DESC,
					CASE WHEN @SortBy = 'Description'			AND @SortMode = 'DESC' THEN [n].[Description]			 END DESC,
					CASE WHEN @SortBy = 'Priority'				AND @SortMode = 'DESC' THEN [n].[Priority]				 END DESC,
					CASE WHEN @SortBy = 'QueueID'				AND @SortMode = 'DESC' THEN [n].[QueueID]				 END DESC,
					CASE WHEN @SortBy = 'MaxRetries'			AND @SortMode = 'DESC' THEN [n].[MaxRetries]			 END DESC,
					CASE WHEN @SortBy = 'CertificationTypeID'	AND @SortMode = 'DESC' THEN [n].[CertificationTypeID]	 END DESC,
					CASE WHEN @SortBy = 'CreatedOnUtc'			AND @SortMode = 'DESC' THEN [n].[CreatedOnUtc]			 END DESC,
					CASE WHEN @SortBy = 'CreatedBy'				AND @SortMode = 'DESC' THEN [n].[CreatedBy]				 END DESC,
					CASE WHEN @SortBy = 'ModifiedOnUtc'			AND @SortMode = 'DESC' THEN [n].[ModifiedOnUtc]			 END DESC,
					CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC' THEN [n].[ModifiedBy]			 END DESC
			    ) AS RowNum
		FROM     [Notifications] n 
  INNER JOIN     [ServiceTypes] st 
		  ON   n.[ServiceTypeID] = st.[ServiceTypeID]
  INNER JOIN     [NotificationTypes] nt 
		  ON   n.[NotificationTypeID] = nt.[NotificationTypeID]
		WHERE
				 (@ServiceTypeID IS NULL OR [n].[ServiceTypeID] = @ServiceTypeID)
		  AND    (@NotificationTypeID IS NULL OR [n].[NotificationTypeID] = @NotificationTypeID)
		  AND    (@Contains IS NULL OR [n].[Description] LIKE '%' + @Contains + '%')
		  AND    (@CheckScope = 0 OR n.[ServiceTypeID] IN (SELECT [ServiceTypeID] FROM [ServiceTypeUsers] WHERE [Username] = @UserName))


	SELECT [NotificationID], [ServiceTypeID], [ServiceTypeCode], [NotificationTypeID], [NotificationTypeCode], [Description], 
			[Priority],[QueueID], [MaxRetries], [CertificationTypeID], [ActiveReleases], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy]
	  FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO



-------------------------------------- USP_Notifications_PeekDeliveryDataToBeQueued ------------------------------------------------------------------------------------------------------------------


ALTER PROCEDURE [dbo].[USP_Notifications_PeekDeliveryDataToBeQueued]
AS
BEGIN
	
	SELECT TOP 1
		   dd.[DeliveryDataID]
		  ,ne.[NotificationEventID]
		  ,ne.[Priority]
		  ,ne.[QueueID]
		  ,dd.[ChannelID]
		  ,dd.[CertificationTypeID]
		  ,st.[ServiceTypeID]
	 FROM     [DeliveryData] dd
	 JOIN     [NotificationEvents] ne
	   ON  ne.[NotificationEventID] = dd.[NotificationEventID]
	 JOIN     [ServiceTypes] st
	   ON  st.[ServiceTypeCode] = ne.[ServiceTypeCode]
	WHERE  dd.[ParentMessageID] = 0
	  AND  dd.[CreatedOnUtc] < DATEADD(HOUR,-1,GETUTCDATE())
 ORDER BY  dd.[DeliveryDataID]

END
GO
-------------------------------------- USP_Notifications_PeekNotificationEventsFromSnapshot ------------------------------------------------------------------------------------------------------------------


ALTER PROCEDURE [dbo].[USP_Notifications_PeekNotificationEventsFromSnapshot]
	@Limit INT
AS	
BEGIN

	SELECT TOP (@Limit)
	   ne.[NotificationEventID]
      ,ne.[ServiceTypeCode]
      ,ne.[NotificationTypeCode]
      ,ne.[Priority]
      ,ne.[QueueID]
      ,ne.[MaxRetries]
      ,ne.[CompanyID]
      ,ne.[CustomerID]
      ,ne.[OrderID]
      ,ne.[ServiceID]
	  ,ne.[ContractCode]
	  ,ne.[UniqueContextCode]
      ,ne.[CustomInfo]
      ,ne.[CreatedOnUtc]
      ,ne.[CreatedBy]
	  ,ne.[LanguageIsoCode]

	  ,(    /*
			Get NotificationEventParameters XML for NotificationEventParametersCollection object
			(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/NotificationEventParametersCollection.cs)
			*/
			SELECT TOP 1 (
				SELECT
				   [NotificationEventID]
				  ,[ParameterName]
				  ,[ParameterValue]
				  ,[ParameterTypeID]
				  ,[ToObfuscate]
				  ,[CreatedOnUtc]
				  ,[CreatedBy]
				FROM [NotificationEventParameters]
				WHERE [NotificationEventID] = ne.[NotificationEventID]
				FOR XML PATH('NotificationEventParameter'), TYPE
			) FOR XML PATH('Items'), ROOT('NotificationEventParametersCollection')
	   ) [NotificationEventParameters]

      ,nes.[DeliveryDataCount]
	  ,nes.[ToDelete]

	  FROM [NotificationEvents] ne
	  INNER JOIN [NotificationEventsSnapshot] nes ON ne.[NotificationEventID] = nes.[NotificationEventID]
	ORDER BY nes.[NotificationEventID]

END
GO

---------------------------------------- SCRIPT REVISIONE MITTENTE (Service type section) ---------------------------------------------------- 


---------------------------------------- ServiceTypeProviderSenders ---------------------------------------------------- 


IF NOT EXISTS
      (SELECT *
       FROM INFORMATION_SCHEMA.TABLES
       WHERE TABLE_NAME = 'ServiceTypeProviderSenders')
   BEGIN
      CREATE TABLE dbo.ServiceTypeProviderSenders
      (
         [ServiceTypeProviderSenderID]    INT PRIMARY KEY IDENTITY (1,1),
         ServiceTypeProviderID            INT NOT NULL,
         LanguageID                       INT NOT NULL,
         Sender                           VARCHAR (255),
         CreatedOnUtc                     DATETIME NOT NULL,
         CreatedBy                        NVARCHAR (50) NOT NULL,
         ModifiedOnUtc                    DATETIME,
         ModifiedBy                       NVARCHAR (50)
      )


      ALTER TABLE dbo.ServiceTypeProviderSenders
         ADD CONSTRAINT FK_ServiceTypeProviderSenders_Languages FOREIGN KEY
               (LanguageID)
               REFERENCES dbo.Languages (LanguageID)

      ALTER TABLE [dbo].[ServiceTypeProviderSenders]
         ADD CONSTRAINT [FK_ServiceTypeProviderSenders_ServiceTypeProviders] FOREIGN KEY
                ([ServiceTypeProviderID])
               REFERENCES [dbo].[ServiceTypeProviders] ([ServiceTypeProviderID])
                  ON DELETE CASCADE
                  ON UPDATE CASCADE

   END
GO

---------------------------------------- USP_Notifications_GetServiceTypeProviderSenders -----------------------------------------------------------

IF EXISTS
      (SELECT *
       FROM sys.objects
       WHERE     type = 'P'
             AND name = 'USP_Notifications_GetServiceTypeProviderSenders')
   BEGIN
      DROP PROCEDURE dbo.USP_Notifications_GetServiceTypeProviderSenders;
   END
GO

CREATE PROCEDURE dbo.USP_Notifications_GetServiceTypeProviderSenders @ServiceTypeProviderID INT
AS
BEGIN
   SELECT t.[ServiceTypeProviderSenderID],
          t.ServiceTypeProviderID,
          t.LanguageID,
          t.Sender,
          t.CreatedOnUtc,
          t.CreatedBy,
          t.ModifiedOnUtc,
          t.ModifiedBy
   FROM [ServiceTypeProviderSenders] AS t
   WHERE t.ServiceTypeProviderID = @ServiceTypeProviderID
END
GO
----------------------------------------  USP_Notifications_PutScopedServiceType-----------------------------------------

ALTER PROCEDURE [dbo].[USP_Notifications_PutScopedServiceType] @ServiceTypeID   INT,
                                                               @Description     NVARCHAR (255),
                                                               @Providers       XML,
                                                               @UserName        NVARCHAR (50)
AS
BEGIN
   DECLARE @now   DATETIME = GETUTCDATE ()

   IF NOT EXISTS
         (SELECT *
          FROM [ServiceTypes]
          WHERE ServiceTypeID = @ServiceTypeID)
      BEGIN
         RAISERROR (
            'VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.',
            16,
            1);
         RETURN;
      END

   DECLARE @RC   INT
   EXEC
      @RC = [dbo].[USP_Notifications_CheckUserScope]@UserName, @ServiceTypeID;

   IF (@RC = 0)
      RETURN;

   BEGIN TRANSACTION

   BEGIN TRY
      DECLARE @temp   TABLE (ProviderID    INT, Sender    NVARCHAR (MAX))

      INSERT INTO @temp (ProviderID, Sender)
         (SELECT x.v.value ('(ProviderID/text())[1]', 'INT') ProviderID,
                 x.v.value ('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
          FROM @Providers.nodes
               ('//DeliveryProvidersCollection/Items/ServiceTypeProvider')
               x (v))


      IF EXISTS
            (SELECT *
             FROM @temp tmp
                  LEFT JOIN DeliveryProviders p
                     ON p.ProviderID = tmp.ProviderID
             WHERE p.ProviderID IS NULL)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_DELIVERY_PROVIDERS|Some Delivery Providers chosen for this Service Type do not exist.',
               16,
               1);
            RETURN;
         END


      IF EXISTS
            (SELECT *
             FROM @temp tmp
                  LEFT JOIN ServiceTypeProviders p
                     ON     p.ProviderID = tmp.ProviderID
                        AND p.ServiceTypeID = @ServiceTypeID
             WHERE p.ProviderID IS NULL)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS|Some Service Type Providers do not exist.',
               16,
               1);
            RETURN;
         END


      /* Prevent Code or Description Edit on _COMMON_ ServiceType */
      IF (@ServiceTypeID ! = 0)
         BEGIN
            /* Update ServiceType */
            UPDATE[ServiceTypes]
            SET Description = @Description,
                ModifiedBy = @UserName,
                ModifiedOnUtc = @now
            WHERE     ServiceTypeID = @ServiceTypeID
                  AND Description ! = @Description
         END


      /* Update ServiceTypeProviders */
      UPDATE p
      SET p.Sender = tmp.Sender,
          p.ModifiedBy = @UserName,
          p.ModifiedOnUtc = @now
      FROM [ServiceTypeProviders] p
           INNER JOIN @temp tmp
              ON     tmp.ProviderID = p.ProviderID
                 AND p.ServiceTypeID = @ServiceTypeID
      WHERE p.Sender ! = tmp.Sender

      --******************************************************************************************************
      --**************************SenderTypeProviderSenders***************************************************
      --******************************************************************************************************

      DECLARE @hProviders AS INT;
      EXEC sp_xml_preparedocument @hProviders OUTPUT, @Providers;

      DECLARE @tbServiceTypeProviderSenders TABLE (
                                                     ServiceTypeProviderID    INT,
                                                     LanguageID    INT,
                                                     SenderTypeProviderSender    NVARCHAR (MAX));

      INSERT INTO @tbServiceTypeProviderSenders (ServiceTypeProviderID,
                                                 LanguageID,
                                                 SenderTypeProviderSender)
         (SELECT ServiceTypeProviderID, LanguageID, SenderTypeProviderSender
          FROM OPENXML (
                  @hProviders,
                  '//DeliveryProvidersCollection/Items/ServiceTypeProvider/ServiceTypeProviderSenders/ServiceTypeProviderSender')
                  WITH (ServiceTypeProviderID [int] 'ServiceTypeProviderID',
                        LanguageID [int] 'LanguageID',
                        SenderTypeProviderSender [varchar] (MAX) 'Sender'));


      DECLARE @serviceTypeProviderID   INT;
      DECLARE @languageID   INT;
      DECLARE @senderTypeProviderSender   VARCHAR (MAX);

      DECLARE
         ServiceTypeProviderSender_cursor CURSOR FOR
            SELECT ServiceTypeProviderID,
                   LanguageID,
                   SenderTypeProviderSender
            FROM @tbServiceTypeProviderSenders;

      OPEN ServiceTypeProviderSender_cursor;

      FETCH NEXT FROM ServiceTypeProviderSender_cursor
           INTO @serviceTypeProviderID,
                @languageID,
                @senderTypeProviderSender;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         IF EXISTS
               (SELECT TOP 1 1
                FROM @tbServiceTypeProviderSenders AS s
                     INNER JOIN Languages AS l ON l.LanguageID = s.LanguageID
                WHERE 1 = 1 AND l.IsoCode = 'default')
            BEGIN
               RAISERROR (
                  'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
                  16,
                  1);
               RETURN;
            END

         IF EXISTS
               (SELECT TOP 1 1
                FROM @tbServiceTypeProviderSenders
                WHERE     1 = 1
                      AND ServiceTypeProviderID = @serviceTypeProviderID
                      AND LanguageID = @languageID
                GROUP BY ServiceTypeProviderID, LanguageID
                HAVING count (ServiceTypeProviderID) > 1)
            BEGIN
               RAISERROR (
                  'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
                  16,
                  1);
               RETURN;
            END

         IF EXISTS
               (SELECT TOP 1 1
                FROM [ServiceTypeProviderSenders]
                WHERE     1 = 1
                      AND ServiceTypeProviderID = @serviceTypeProviderID
                      AND LanguageID = @languageID)
            BEGIN
               UPDATE[ServiceTypeProviderSenders]
               SET Sender = @senderTypeProviderSender,
                   ModifiedBy = @UserName,
                   ModifiedOnUtc = @now
               WHERE     1 = 1
                     AND ServiceTypeProviderID = @serviceTypeProviderID
                     AND LanguageID = @languageID;
            END
      END

      CLOSE ServiceTypeProviderSender_cursor;
      DEALLOCATE ServiceTypeProviderSender_cursor;
      EXEC sp_xml_removedocument @hProviders;

      COMMIT TRANSACTION
   END TRY
   BEGIN CATCH
      ROLLBACK TRANSACTION

      DECLARE
         @ErrorMessage    NVARCHAR (4000),
         @ErrorSeverity   INT,
         @ErrorState      INT;
      SELECT @ErrorMessage = ERROR_MESSAGE (),
             @ErrorSeverity = ERROR_SEVERITY (),
             @ErrorState = ERROR_STATE ();
      RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
   END CATCH
END
GO

---------------------------------------- USP_Notifications_PutServiceType----------------------------------------------------

ALTER PROCEDURE [dbo].[USP_Notifications_PutServiceType] @ServiceTypeID     INT,
                                                         @ServiceTypeCode   VARCHAR (50),
                                                         @Description       NVARCHAR (255),
                                                         @Providers         XML,
                                                         @UserName          NVARCHAR (50)
AS
BEGIN
   IF NOT EXISTS
         (SELECT TOP 1 1
          FROM [ServiceTypes]
          WHERE [ServiceTypeID] = @ServiceTypeID)
      BEGIN
         RAISERROR (
            'VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.',
            16,
            1);
         RETURN;
      END

   IF     (@ServiceTypeID ! = 0)
      AND EXISTS
             (SELECT TOP 1 1
              FROM [ServiceTypes]
              WHERE     [ServiceTypeCode] = @ServiceTypeCode
                    AND [ServiceTypeID] ! = @ServiceTypeID)
      BEGIN
         RAISERROR (
            'VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS|This service type code already exists.',
            16,
            1);
         RETURN;
      END

   DECLARE @now   DATETIME = GETUTCDATE ()

   BEGIN TRANSACTION

   BEGIN TRY
      DECLARE @temp   TABLE (ProviderID    INT, Sender    NVARCHAR (MAX))

      INSERT INTO @temp (ProviderID, Sender)
         (SELECT x.v.value ('(ProviderID/text())[1]', 'INT') ProviderID,
                 x.v.value ('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
          FROM @Providers.nodes
               ('//DeliveryProvidersCollection/Items/ServiceTypeProvider')
               x (v))


      IF EXISTS
            (SELECT TOP 1 1
             FROM @temp tmp
                  LEFT JOIN [DeliveryProviders] p
                     ON p.[ProviderID] = tmp.[ProviderID]
             WHERE p.[ProviderID] IS NULL)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_DELIVERY_PROVIDERS|Some Delivery Providers chosen for this Service Type do not exist.',
               16,
               1);
            RETURN;
         END


      IF EXISTS
            (SELECT TOP 1 1
             FROM @temp tmp
                  INNER JOIN [DeliveryProviders] p
                     ON p.[ProviderID] = tmp.[ProviderID]
                  INNER JOIN [DeliveryProviderTypes] pt
                     ON pt.[ProviderTypeID] = p.[ProviderTypeID]
             GROUP BY pt.[ChannelID], p.[CertificationTypeID]
             HAVING COUNT (tmp.ProviderID) > 1)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_DUPLICATE_DELIVERY_CHANNEL|You can specify only one Delivery Provider for Delivery Channel and Certification Type.',
               16,
               1);
            RETURN;
         END


      /* Prevent Code or Description Edit on _COMMON_ ServiceType */
      IF (@ServiceTypeID ! = 0)
         BEGIN
            /* Update ServiceType */
            UPDATE[ServiceTypes]
            SET ServiceTypeCode = @ServiceTypeCode,
                Description = @Description,
                ModifiedBy = @UserName,
                ModifiedOnUtc = @now
            WHERE     ServiceTypeID = @ServiceTypeID
                  AND (   ServiceTypeCode ! = @ServiceTypeCode
                       OR Description ! = @Description)
         END


      /* Update ServiceTypeProviders */
      UPDATE p
      SET p.Sender = tmp.Sender,
          p.ModifiedBy = @UserName,
          p.ModifiedOnUtc = @now
      FROM [ServiceTypeProviders] p
           INNER JOIN @temp tmp
              ON     tmp.ProviderID = p.ProviderID
                 AND p.ServiceTypeID = @ServiceTypeID
      WHERE p.Sender ! = tmp.Sender



      /* Insert New ServiceTypeProviders */
      /*INSERT INTO [ServiceTypeProviders] (ServiceTypeID,
                                          ProviderID,
                                          Sender,
                                          CreatedBy,
                                          CreatedOnUtc)
         SELECT @ServiceTypeID,
                tmp.ProviderID,
                tmp.Sender,
                @UserName,
                @now
         FROM @temp tmp
         WHERE NOT EXISTS
                  (SELECT *
                   FROM ServiceTypeProviders
                   WHERE     ServiceTypeID = @ServiceTypeID
                         AND ProviderID = tmp.ProviderID)*/



      DECLARE @tbNewServiceTypeProviders TABLE
                                         (
                                            ServiceTypeProviderID    INT,
                                            ProviderID               INT
                                         );

      DECLARE @ProviderID   INT;
      DECLARE @Sender   VARCHAR (MAX);
      DECLARE @NewServiceTypeProviderID   INT;

      DECLARE
         ServiceTypeProvider_cursor CURSOR FOR
            SELECT tmp.ProviderID, tmp.Sender
            FROM @temp tmp
            WHERE NOT EXISTS
                     (SELECT *
                      FROM ServiceTypeProviders
                      WHERE     ServiceTypeID = @ServiceTypeID
                            AND ProviderID = tmp.ProviderID);

      OPEN ServiceTypeProvider_cursor;

      FETCH NEXT FROM ServiceTypeProvider_cursor   INTO @ProviderID, @Sender;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         INSERT INTO [ServiceTypeProviders] (ServiceTypeID,
                                             ProviderID,
                                             Sender,
                                             CreatedBy,
                                             CreatedOnUtc)
         VALUES (@ServiceTypeID,
                 @ProviderID,
                 @Sender,
                 @UserName,
                 @now);

         SET @NewServiceTypeProviderID = SCOPE_IDENTITY ();

         INSERT INTO @tbNewServiceTypeProviders (ServiceTypeProviderID,
                                                 ProviderID)
         VALUES (@NewServiceTypeProviderID, @ProviderID);

         FETCH NEXT FROM ServiceTypeProvider_cursor
              INTO @ProviderID, @Sender;
      END

      CLOSE ServiceTypeProvider_cursor;
      DEALLOCATE ServiceTypeProvider_cursor;

      /* Delete Missing ServiceTypeProviders */
      DELETE[ServiceTypeProviders]
      WHERE     ServiceTypeID = @ServiceTypeID
            AND ProviderID NOT IN (SELECT ProviderID FROM @temp);


      --***********************************************************************************************
      --***********************************************************************************************
      --***********************************************************************************************
      --***********************************SenderTypeProviderSenders***********************************

      DECLARE @hProviders AS INT;
      EXEC sp_xml_preparedocument @hProviders OUTPUT, @Providers;

      DECLARE @tbServiceTypeProviderSenders TABLE (
                                                     ProviderID    INT,
                                                     ServiceTypeProviderID    INT,
                                                     LanguageID    INT,
                                                     SenderTypeProviderSender    NVARCHAR (MAX));

      INSERT INTO @tbServiceTypeProviderSenders (ProviderID,
                                                 ServiceTypeProviderID,
                                                 LanguageID,
                                                 SenderTypeProviderSender)
         (SELECT ProviderID,
                 ServiceTypeProviderID,
                 LanguageID,
                 SenderTypeProviderSender
          FROM OPENXML (
                  @hProviders,
                  '//DeliveryProvidersCollection/Items/ServiceTypeProvider/ServiceTypeProviderSenders/ServiceTypeProviderSender')
                  WITH (ProviderID [int] '../../ProviderID',
                        ServiceTypeProviderID [int] 'ServiceTypeProviderID',
                        LanguageID [int] 'LanguageID',
                        SenderTypeProviderSender [varchar] (MAX) 'Sender'));

      DECLARE @providerID_Senders   INT;
      DECLARE @serviceTypeProviderID   INT;
      DECLARE @languageID   INT;
      DECLARE @senderTypeProviderSender   VARCHAR (MAX);

      DECLARE
         ServiceTypeProviderSender_cursor CURSOR FOR
            SELECT ProviderID,
                   ServiceTypeProviderID,
                   LanguageID,
                   SenderTypeProviderSender
            FROM @tbServiceTypeProviderSenders;


      OPEN ServiceTypeProviderSender_cursor;

      FETCH NEXT FROM ServiceTypeProviderSender_cursor
           INTO @providerID_Senders,
                @serviceTypeProviderID,
                @languageID,
                @senderTypeProviderSender;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         IF EXISTS
               (SELECT TOP 1 1
                FROM @tbServiceTypeProviderSenders AS s
                     INNER JOIN Languages AS l ON l.LanguageID = s.LanguageID
                WHERE 1 = 1 AND l.IsoCode = 'default')
            BEGIN
               RAISERROR (
                  'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
                  16,
                  1);
               RETURN;
            END

         IF EXISTS
               (SELECT TOP 1 1
                FROM @tbServiceTypeProviderSenders
                WHERE     1 = 1
                      AND ServiceTypeProviderID = @serviceTypeProviderID
                      AND LanguageID = @languageID
                GROUP BY ServiceTypeProviderID, LanguageID
                HAVING count (ServiceTypeProviderID) > 1)
            BEGIN
               RAISERROR (
                  'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
                  16,
                  1);
               RETURN;
            END

         IF EXISTS
               (SELECT TOP 1 1
                FROM [ServiceTypeProviderSenders]
                WHERE     1 = 1
                      AND ServiceTypeProviderID = @serviceTypeProviderID
                      AND LanguageID = @languageID)
            BEGIN
               UPDATE[ServiceTypeProviderSenders]
               SET Sender = @senderTypeProviderSender,
                   ModifiedBy = @UserName,
                   ModifiedOnUtc = @now
               WHERE     1 = 1
                     AND ServiceTypeProviderID = @serviceTypeProviderID
                     AND LanguageID = @languageID;
            END
         ELSE
            BEGIN
               IF @serviceTypeProviderID <= 0
                  BEGIN
                     SET @serviceTypeProviderID =
                            (SELECT TOP 1 ServiceTypeProviderID
                             FROM @tbNewServiceTypeProviders
                             WHERE ProviderID = @providerID_Senders);

                     INSERT INTO [ServiceTypeProviderSenders] (
                                    ServiceTypeProviderID,
                                    LanguageID,
                                    Sender,
                                    CreatedBy,
                                    CreatedOnUtc)
                     VALUES (@serviceTypeProviderID,
                             @languageID,
                             @senderTypeProviderSender,
                             @UserName,
                             @now);

                     UPDATE @tbServiceTypeProviderSenders
                     SET ServiceTypeProviderID = @serviceTypeProviderID
                     WHERE     ProviderID = @providerID_Senders
                           AND LanguageID = @languageID;
                  END
               ELSE
                  BEGIN
                     
                     IF EXISTS
                           (SELECT TOP 1 1
                            FROM @tbNewServiceTypeProviders AS t
                            WHERE t.ProviderID = @providerID_Senders)
                        BEGIN
                           SET @serviceTypeProviderID =
                                  (SELECT TOP 1 t.ServiceTypeProviderID
                                   FROM @tbNewServiceTypeProviders AS t
                                   WHERE t.ProviderID = @providerID_Senders);

                           INSERT INTO [ServiceTypeProviderSenders] (
                                          ServiceTypeProviderID,
                                          LanguageID,
                                          Sender,
                                          CreatedBy,
                                          CreatedOnUtc)
                           VALUES (@serviceTypeProviderID,
                                   @languageID,
                                   @senderTypeProviderSender,
                                   @UserName,
                                   @now);

                           UPDATE @tbServiceTypeProviderSenders
                           SET ServiceTypeProviderID =
                                  @serviceTypeProviderID
                           WHERE     ProviderID = @providerID_Senders
                                 AND LanguageID = @languageID;
                        END
                     ELSE
                        BEGIN
                           INSERT INTO [ServiceTypeProviderSenders] (
                                          ServiceTypeProviderID,
                                          LanguageID,
                                          Sender,
                                          CreatedBy,
                                          CreatedOnUtc)
                           VALUES (@serviceTypeProviderID,
                                   @languageID,
                                   @senderTypeProviderSender,
                                   @UserName,
                                   @now);
                        END
                  END
            END


         DELETE[ServiceTypeProviderSenders]
         WHERE     1 = 1
               AND ServiceTypeProviderID = @serviceTypeProviderID
               AND LanguageID NOT IN
                      (SELECT LanguageID
                       FROM @tbServiceTypeProviderSenders
                       WHERE ServiceTypeProviderID = @serviceTypeProviderID);

         FETCH NEXT FROM ServiceTypeProviderSender_cursor
              INTO @providerID_Senders,
                   @serviceTypeProviderID,
                   @languageID,
                   @senderTypeProviderSender;
      END



      CLOSE ServiceTypeProviderSender_cursor;
      DEALLOCATE ServiceTypeProviderSender_cursor;

      DECLARE
         stp_cursor CURSOR FOR
            SELECT tmp.ProviderID
            FROM @temp tmp
            WHERE EXISTS
                     (SELECT *
                      FROM ServiceTypeProviders
                      WHERE     ServiceTypeID = @ServiceTypeID
                            AND ProviderID = tmp.ProviderID);

      OPEN stp_cursor;

      FETCH NEXT FROM stp_cursor   INTO @ProviderID;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         DELETE[ServiceTypeProviderSenders]
         WHERE [ServiceTypeProviderSenders].ServiceTypeProviderID IN
                  (SELECT a.ServiceTypeProviderID
                   FROM [ServiceTypeProviders] AS a
                   WHERE     a.ServiceTypeID = @ServiceTypeID
                         AND a.ProviderID = @ProviderID
                         AND a.ServiceTypeProviderID NOT IN
                                (SELECT b.ServiceTypeProviderID
                                 FROM @tbServiceTypeProviderSenders AS b
                                 WHERE b.ProviderID = a.ProviderID));

         FETCH NEXT FROM stp_cursor   INTO @ProviderID;
      END

      CLOSE stp_cursor;
      DEALLOCATE stp_cursor;

      /*SELECT *
      FROM [ServiceTypeProviderSenders] AS a
           INNER JOIN [ServiceTypeProviders] AS b
              ON b.ServiceTypeProviderID = a.ServiceTypeProviderID;*/

      EXEC sp_xml_removedocument @hProviders;

      COMMIT TRANSACTION
   --ROLLBACK TRANSACTION
   END TRY
   BEGIN CATCH
      ROLLBACK TRANSACTION
      --CLOSE ServiceTypeProviderSender_cursor;
      --DEALLOCATE ServiceTypeProviderSender_cursor;
      --EXEC sp_xml_removedocument @hProviders;
      DECLARE
         @ErrorMessage    NVARCHAR (4000),
         @ErrorSeverity   INT,
         @ErrorState      INT;
      SELECT @ErrorMessage = ERROR_MESSAGE (),
             @ErrorSeverity = ERROR_SEVERITY (),
             @ErrorState = ERROR_STATE ();
      RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
   END CATCH
END
GO
---------------------------------------- USP_Notifications_PostServiceType-----------------------------------------
ALTER PROCEDURE [dbo].[USP_Notifications_PostServiceType] @ServiceTypeCode       VARCHAR (50),
                                                          @Description           NVARCHAR (255),
                                                          @Providers             XML,
                                                          @UserName              NVARCHAR (50),
                                                          @ID                    INT OUTPUT
AS
BEGIN
   IF EXISTS
         (SELECT TOP 1 1
          FROM [ServiceTypes]
          WHERE ServiceTypeCode = @ServiceTypeCode)
      BEGIN
         RAISERROR (
            'VLD_NOTIFICATION_SERVICE_TYPE_CODE_ALREADY_EXISTS|This service type code already exists.',
            16,
            1);
         RETURN;
      END

   BEGIN TRANSACTION

   BEGIN TRY
      DECLARE @temp   TABLE (ProviderID    INT, Sender    NVARCHAR (MAX))

      INSERT INTO @temp (ProviderID, Sender)
         (SELECT x.v.value ('(ProviderID/text())[1]', 'INT') ProviderID,
                 x.v.value ('(Sender/text())[1]', 'NVARCHAR(MAX)') Sender
          FROM @Providers.nodes
               ('//DeliveryProvidersCollection/Items/ServiceTypeProvider')
               x (v))


      IF EXISTS
            (SELECT TOP 1 1
             FROM @temp tmp
                  LEFT JOIN [DeliveryProviders] p
                     ON p.[ProviderID] = tmp.[ProviderID]
             WHERE p.[ProviderID] IS NULL)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_DELIVERY_PROVIDERS|Some Delivery Providers chosen for this Service Type do not exist.',
               16,
               1);
            RETURN;
         END


      IF EXISTS
            (SELECT TOP 1 1
             FROM @temp tmp
                  INNER JOIN [DeliveryProviders] p
                     ON p.[ProviderID] = tmp.[ProviderID]
                  INNER JOIN [DeliveryProviderTypes] pt
                     ON pt.[ProviderTypeID] = p.[ProviderTypeID]
             GROUP BY pt.[ChannelID], p.[CertificationTypeID]
             HAVING COUNT (tmp.ProviderID) > 1)
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_DUPLICATE_DELIVERY_CHANNEL|You can specify only one Delivery Provider for Delivery Channel and Certification Type.',
               16,
               1);
            RETURN;
         END


      DECLARE @now   DATETIME = GETUTCDATE ()

      INSERT INTO [ServiceTypes] (ServiceTypeCode,
                                  Description,
                                  CreatedBy,
                                  CreatedOnUtc)
      VALUES (@ServiceTypeCode,
              @Description,
              @UserName,
              @now)

      SET @ID = SCOPE_IDENTITY ();

      /*INSERT INTO [ServiceTypeProviders] (ServiceTypeID,
                                          ProviderID,
                                          Sender,
                                          CreatedBy,
                                          CreatedOnUtc)
         SELECT @ID, ProviderID, Sender, @UserName, @now FROM @temp*/


      DECLARE @tbNewServiceTypeProviders TABLE
                                         (
                                            ServiceTypeProviderID    INT,
                                            ProviderID               INT
                                         );

      DECLARE
         ServiceTypeProvider_cursor CURSOR FOR
            SELECT ProviderID, Sender FROM @temp;

      DECLARE @ProviderID   INT;
      DECLARE @Sender   VARCHAR (MAX);
      DECLARE @NewServiceTypeProviderID   INT;

      OPEN ServiceTypeProvider_cursor;

      FETCH NEXT FROM ServiceTypeProvider_cursor   INTO @ProviderID, @Sender;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         INSERT INTO [ServiceTypeProviders] (ServiceTypeID,
                                             ProviderID,
                                             Sender,
                                             CreatedBy,
                                             CreatedOnUtc)
         VALUES (@ID,
                 @ProviderID,
                 @Sender,
                 @UserName,
                 @now);

         SET @NewServiceTypeProviderID = SCOPE_IDENTITY ();

         INSERT INTO @tbNewServiceTypeProviders (ServiceTypeProviderID,
                                                 ProviderID)
         VALUES (@NewServiceTypeProviderID, @ProviderID);

         FETCH NEXT FROM ServiceTypeProvider_cursor
              INTO @ProviderID, @Sender;
      END

      CLOSE ServiceTypeProvider_cursor;
      DEALLOCATE ServiceTypeProvider_cursor;

      --********************************************************************************************
      --********************************Insert ServiceTypeProviderSerders***************************
      --********************************************************************************************
      DECLARE @hProviders AS INT;
      EXEC sp_xml_preparedocument @hProviders OUTPUT, @Providers;

      DECLARE @tbServiceTypeProviderSenders TABLE (
                                                     ProviderID    INT,
                                                     ServiceTypeProviderID    INT,
                                                     LanguageID    INT,
                                                     SenderTypeProviderSender    NVARCHAR (MAX));

      INSERT INTO @tbServiceTypeProviderSenders (ProviderID,
                                                 ServiceTypeProviderID,
                                                 LanguageID,
                                                 SenderTypeProviderSender)
         (SELECT ProviderID,
                 ServiceTypeProviderID,
                 LanguageID,
                 SenderTypeProviderSender
          FROM OPENXML (
                  @hProviders,
                  '//DeliveryProvidersCollection/Items/ServiceTypeProvider/ServiceTypeProviderSenders/ServiceTypeProviderSender')
                  WITH (ProviderID [int] '../../ProviderID',
                        ServiceTypeProviderID [int] 'ServiceTypeProviderID',
                        LanguageID [int] 'LanguageID',
                        SenderTypeProviderSender [varchar] (MAX) 'Sender'));

      IF EXISTS
            (SELECT TOP 1 1
             FROM @tbServiceTypeProviderSenders AS s
                  INNER JOIN Languages AS l ON l.LanguageID = s.LanguageID
             WHERE 1 = 1 AND l.IsoCode = 'default')
         BEGIN
            RAISERROR (
               'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
               16,
               1);
            RETURN;
         END

      DECLARE @providerID_Senders   INT;
      DECLARE @serviceTypeProviderID   INT;
      DECLARE @languageID   INT;
      DECLARE @senderTypeProviderSender   VARCHAR (MAX);

      DECLARE
         ServiceTypeProviderSender_cursor CURSOR FOR
            SELECT ProviderID,
                   ServiceTypeProviderID,
                   LanguageID,
                   SenderTypeProviderSender
            FROM @tbServiceTypeProviderSenders;

      OPEN ServiceTypeProviderSender_cursor;

      FETCH NEXT FROM ServiceTypeProviderSender_cursor
           INTO @providerID_Senders,
                @serviceTypeProviderID,
                @languageID,
                @senderTypeProviderSender;

      WHILE @@FETCH_STATUS = 0
      BEGIN
         IF EXISTS
               (SELECT TOP 1 1
                FROM @tbServiceTypeProviderSenders
                WHERE     1 = 1
                      AND ServiceTypeProviderID = @serviceTypeProviderID
                      AND LanguageID = @languageID
                GROUP BY ServiceTypeProviderID, LanguageID
                HAVING count (ServiceTypeProviderID) > 1)
            BEGIN
               RAISERROR (
                  'VLD_NOTIFICATION_SERVICE_TYPE_SENDER_DUPLICATE_DELIBERY_LANGUAGE|You can specify only one delivery provider for the language.',
                  16,
                  1);
               RETURN;
            END

         SET @serviceTypeProviderID =
                (SELECT TOP 1 ServiceTypeProviderID
                 FROM @tbNewServiceTypeProviders
                 WHERE ProviderID = @providerID_Senders);

         INSERT INTO [ServiceTypeProviderSenders] (ServiceTypeProviderID,
                                                   LanguageID,
                                                   Sender,
                                                   CreatedBy,
                                                   CreatedOnUtc)
         VALUES (@serviceTypeProviderID,
                 @languageID,
                 @senderTypeProviderSender,
                 @UserName,
                 @now);

         FETCH NEXT FROM ServiceTypeProviderSender_cursor
              INTO @providerID_Senders,
                   @serviceTypeProviderID,
                   @languageID,
                   @senderTypeProviderSender;
      END

      CLOSE ServiceTypeProviderSender_cursor;
      DEALLOCATE ServiceTypeProviderSender_cursor;
      EXEC sp_xml_removedocument @hProviders;

      COMMIT TRANSACTION
   --ROLLBACK TRANSACTION
   END TRY
   BEGIN CATCH
      ROLLBACK TRANSACTION

      DECLARE
         @ErrorMessage    NVARCHAR (4000),
         @ErrorSeverity   INT,
         @ErrorState      INT;
      SELECT @ErrorMessage = ERROR_MESSAGE (),
             @ErrorSeverity = ERROR_SEVERITY (),
             @ErrorState = ERROR_STATE ();
      RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
   END CATCH
END
GO

---------------------------------------- SCRIPT REVISIONE MITTENTE (Notification section ) ----------------------------------------------------

----------------------------------------  ADD LanguageID in NotificationSenders and in UK_NotificationSenders Contraint ------------------------

IF NOT EXISTS
      (SELECT *
       FROM INFORMATION_SCHEMA.COLUMNS
       WHERE     TABLE_NAME = 'NotificationSenders'
             AND COLUMN_NAME = 'LanguageID ')
   BEGIN
      ALTER TABLE dbo.NotificationSenders
         ADD LanguageID INT NOT NULL DEFAULT 1;


      ALTER TABLE dbo.NotificationSenders
         ADD CONSTRAINT FK_NotificationSenders_Languages FOREIGN KEY
               (LanguageID)
               REFERENCES dbo.Languages (LanguageID)
   END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc 
			INNER JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE cu 
			ON cu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME 
			WHERE 
				tc.CONSTRAINT_TYPE = 'UNIQUE'
				AND tc.TABLE_NAME = 'NotificationSenders'
				AND cu.COLUMN_NAME = 'LanguageID')
BEGIN 
	ALTER TABLE NotificationSenders DROP CONSTRAINT UK_NotificationSenders;
	ALTER TABLE [dbo].[NotificationSenders] ADD CONSTRAINT [UK_NotificationSenders] UNIQUE NONCLUSTERED 
	(
		[NotificationID] ASC,
		[ProviderTypeID] ASC,
		[LanguageID] ASC
	)
END




---------------------------------------- USP_Notifications_GetNotificationSenders ---------------------------------------------------- 
GO
ALTER PROCEDURE [dbo].[USP_Notifications_GetNotificationSenders]
	@NotificationID INT
AS
BEGIN
	
	SELECT
		 [NotificationSenderID]
		,[NotificationID]
		,[ProviderTypeID]
		,[Sender]
		,[LanguageID]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy]
	FROM [NotificationSenders]
	WHERE 	
		[NotificationID] = @NotificationID

END
GO




---------------------------------------- COMMON SCRIPTS (QUEUE, REPLYTO, REVISIONE MITTENTE) ---------------------------------------------------- 



---------------------------------------- USP_Notifications_SendNotification ---------------------------------------------------- 


ALTER PROCEDURE [dbo].[USP_Notifications_SendNotification]
	@ServiceTypeCode VARCHAR(50),
	@NotificationTypeCode VARCHAR(50),
	@LanguageIsoCode VARCHAR(8),

	@Addresses XML,
	@Parameters XML,

	@Attachments XML = NULL,
	@MaxMailSize INT = 10485760, /* byte (10 MEGABYTE) */
	@TempFilesExpireMinutes INT = 30,

	@CompanyID INT = NULL,
	@CustomerID INT = NULL,
	@OrderID VARCHAR(50) = NULL,
	@ServiceID INT = NULL,
	@ContractCode VARCHAR(50) = NULL,
	@UniqueContextCode VARCHAR(50) = NULL,
	@CustomInfo NVARCHAR(MAX) = NULL,

	@UserName NVARCHAR(50),
	
    @ReplyTo NVARCHAR (50) = NULL,
	@ServiceTypeID INT OUTPUT,
	@NotificationEventID INT OUTPUT,
	@Priority INT OUTPUT,
	@QueueID INT = 2 OUTPUT,
	@SenderCustom varchar(255) = NULL
AS
BEGIN
	
	/* Entity Framework Work Around: use this snippet when EF doesn't detect return type */
	IF(1 = 0)
	BEGIN
		SET FMTONLY OFF
		/* Force Return Type */
		SELECT 1 AS [DeliveryDataID], 1 AS [ChannelID], 1 AS [CertificationTypeID]
	END


	DECLARE @RC INT,
		@NotificationTypeID INT = NULL,
		@LanguageID INT = NULL;


	SELECT TOP 1 @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = @ServiceTypeCode
	IF (@ServiceTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END

	/* Cannot use "_COMMON_" ServiceType directly */
	IF(@ServiceTypeID = 0)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_CANNOT_USE_COMMON_SERVICE_TYPE|Cannot use "_COMMON_" Service Type.', 16, 1);
		RETURN;
	END


	/* Check Scope */
	EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
	IF(@RC=0) RETURN;


	SELECT TOP 1 @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = @NotificationTypeCode
	IF (@NotificationTypeID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END


	SELECT TOP 1 @LanguageID = [LanguageID] FROM [Languages] WHERE [IsoCode] = @LanguageIsoCode


	/* 
	Parsing @Addresses 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev11/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/DeliveryAddressesCollection.cs)
	*/
	DECLARE @ParsedAddresses TABLE([Address] NVARCHAR(255), [AddressType] VARCHAR(50));
	INSERT INTO @ParsedAddresses ([Address], [AddressType])
	(SELECT
		x.v.value('(Address/text())[1]', 'nvarchar(255)') [Address], 
		UPPER(x.v.value('(AddressType/text())[1]', 'varchar(50)')) [AddressType]
	FROM @Addresses.nodes('//DeliveryAddressesCollection/Items/DeliveryAddress') x(v))

	/* Parse Email and SMS Addresses */
	DECLARE @TabAddresses TABLE([Address] NVARCHAR(1000), [ChannelID] INT, [LanguageID] INT);
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID])
	(SELECT a.[Address],
			  (CASE 
				WHEN a.[AddressType] = 'MAIL' THEN 1 /* Email */
				WHEN a.[AddressType] = 'PHONE' THEN 2 /* SMS */
				END
			  ),
			  ISNULL(@LanguageID, 0)
	   FROM   @ParsedAddresses a 
	  WHERE a.[AddressType] != 'PUSHTO-USER'
		AND a.[AddressType] != 'PUSHTO-TOPIC')

	/* Parse PushTo-User Addresses */
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID])
	(SELECT    (SELECT 'Token' As [Type], ud.[DeviceID] As [Value], pp.[PushProviderName] as [Provider] FOR XML PATH('Recipient'))
		   ,   3 /* Push */
		   ,ud.[LanguageID]
	   FROM    @ParsedAddresses a
 INNER JOIN    [UserDevices] ud
		 ON ud.[User] = a.[Address]
		AND ud.[ServiceTypeID] = @ServiceTypeID
 INNER JOIN	   [PushProviders] pp
		ON  pp.[PushProviderID] = ud.[PushProviderID]
	  WHERE  a.[AddressType] = 'PUSHTO-USER'
	    AND ud.[Connected] = 1)
 

	/* Parse PushTo-Topic Addresses */
	INSERT INTO @TabAddresses ([Address], [ChannelID], [LanguageID])
	(SELECT    (SELECT 'Topic' As [Type], a.[Address] As [Value] FOR XML PATH('Recipient'))
		   ,   3 /* Push */
		   ,   ISNULL(@LanguageID, 0)
	   FROM    @ParsedAddresses a
	  WHERE  a.[AddressType] = 'PUSHTO-TOPIC')


	/* Check if no Delivery Addresses */
	IF NOT EXISTS (SELECT TOP 1 1 FROM @TabAddresses)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NO_DELIVERY_ADDRESSES|There are no delivery addresses to which to send notification.', 16, 1);
		RETURN;
	END


	IF EXISTS(SELECT TOP 1 1 FROM @TabAddresses a WHERE a.[ChannelID] NOT IN 
				(SELECT pt.[ChannelID] FROM [ServiceTypeProviders] sp 
					INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
					INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
					WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = a.[ChannelID]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_SERVICE_TYPE_SOME_NON_EXISTING_SERVICE_TYPE_PROVIDERS|Some Service Type Providers do not exist.', 16, 1);
		RETURN;
	END


	/* Concatenate ChannelIDs with '|' pipe */
	DECLARE @ChannelIDs VARCHAR(500) = '';
	SELECT @ChannelIDs = @ChannelIDs + LTRIM(STR(a.[ChannelID])) + '|' FROM @TabAddresses a GROUP BY a.[ChannelID]
	SELECT @ChannelIDs = LEFT(@ChannelIDs, LEN(@ChannelIDs) - 1)

	/* Calculate NotificationIDs according to _COMMON_ ServiceType */
	DECLARE @Notifications TABLE ([ServiceTypeID] INT, [NotificationID] INT, [ChannelID] INT, [CertificationTypeID] INT)
	INSERT INTO @Notifications ([ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID])
	(SELECT [ServiceTypeID], [NotificationID], [ChannelID], [CertificationTypeID]
		FROM FN_Notifications_CalculateNotification(@ServiceTypeID, @NotificationTypeID, @ChannelIDs))
	/* Due to this calling of FN_Notifications_CalculateNotification above EF can't detect th Return Type. 
	   Solved it with the snippet at the top */


	/* Check if exists Temlpates for all channels */
	IF EXISTS (SELECT TOP 1 1 FROM @TabAddresses WHERE [ChannelID] NOT IN (SELECT [ChannelID] FROM @Notifications))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
		RETURN;
	END


	
	/* Check if exists Service Type Provider for all Certifications Type */
	IF EXISTS(SELECT TOP 1 1 FROM @Notifications n WHERE n.[CertificationTypeID] NOT IN 
				(SELECT p.[CertificationTypeID] FROM [ServiceTypeProviders] sp 
					INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = sp.[ProviderID]
					INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
					WHERE sp.[ServiceTypeID] = @ServiceTypeID AND pt.[ChannelID] = n.[ChannelID] AND p.[CertificationTypeID] = n.[CertificationTypeID]))
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE_PROVIDER_WITH_CERTIFICATION_TYPE|Service Type Provider with Certification Type do not exist.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Parameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/EventParametersCollection.cs)
	*/
	DECLARE @TabParameters TABLE(ParameterName VARCHAR(50), ParameterValue NVARCHAR(MAX) NULL);
	INSERT INTO @TabParameters (ParameterName, ParameterValue)
	(SELECT
		x.v.value('(ParameterName/text())[1]', 'varchar(50)') ParameterName, 
		x.v.value('(ParameterValue/text())[1]', 'nvarchar(max)') ParameterValue
	FROM @Parameters.nodes('//EventParametersCollection/Items/EventParameter') x(v))
	
	
	DECLARE @paramTemp TABLE (
				[NotificationID] INT NULL, 
				[IsMandatory] BIT NULL, 
				[ToObfuscate] BIT NULL, 
				[ParameterName] VARCHAR(50) NULL, 
				[ParameterTypeID] INT NULL, 
				[ParamName] VARCHAR(50) NULL, 
				[ParamValue] NVARCHAR(MAX) NULL,
				[ChannelID] INT NULL
				);

	INSERT INTO @paramTemp([NotificationID], [IsMandatory], [ToObfuscate], [ParameterName], [ParameterTypeID], [ParamName], [ParamValue], [ChannelID])
		(
				SELECT     p.[NotificationID]
						,  p.[IsMandatory]
						,  p.[ToObfuscate]
						,  p.[ParameterName]
						,  p.[ParameterTypeID]
						,inp.[ParameterName]
						,inp.[ParameterValue]
						,  n.[ChannelID]
				FROM		 [Parameters] p
		  INNER JOIN		 @Notifications n
				  ON	   n.[NotificationID] = p.[NotificationID]
	 FULL OUTER JOIN		 @TabParameters inp 
				  ON	   p.[ParameterName] = inp.[ParameterName]
			   WHERE	   p.[NotificationID] IN (SELECT [NotificationID] FROM @Notifications)
				  OR	   p.[NotificationID] IS NULL
		)

	
	/* Check if Parameters through different Notifications
	have the same ParameterType or ToObfuscate value */
	IF EXISTS (
		SELECT TOP 1 1
		  FROM    @paramTemp p1
	INNER JOIN    @paramTemp p2 
			ON p1.[ParameterName] = p2.[ParameterName] 
		   AND p1.[NotificationID] != p2.[NotificationID]
		   AND p1.[NotificationID] IS NOT NULL
		   AND p2.[NotificationID] IS NOT NULL
		 WHERE p1.[ParameterTypeID] != p2.[ParameterTypeID] 
			OR p1.[ToObfuscate] != p2.[ToObfuscate]
	)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_TEMPLATE_PARAMETERS_CONFLICT|One or more parameters are in conflict.', 16, 1);
		RETURN;
	END
	

	IF EXISTS(SELECT 1 FROM @paramTemp WHERE [NotificationID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
		RETURN;
	END

	IF EXISTS(
		SELECT 1 
		  FROM @paramTemp 
		 WHERE [IsMandatory] = 1 
		   AND CHARINDEX('.', [ParameterName]) = 0 /* Exclude child array parameters */
		   AND [ParamName] IS NULL
	)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED|Missing required parameters.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Attachments (list of Guids)
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev3/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/GuidCollection.cs)
	*/
	DECLARE @tmpAtt TABLE([FileID] UNIQUEIDENTIFIER)
	INSERT INTO @tmpAtt ([FileID])
	(SELECT
		x.v.value('(text())[1]', 'uniqueidentifier') FileID
	FROM @Attachments.nodes('//GuidCollection/Items/guid') x(v))


	DECLARE @TabAttachments TABLE(
				[FileID] UNIQUEIDENTIFIER NULL,
				[TempAttachmentID] INT NULL,
				[FilePath] NVARCHAR(1000) NULL,
				[FileName] NVARCHAR(1000) NULL,
				[FileSize] INT NULL,
				[NotificationEventID] INT NULL,
				[CreatedOnUtc] DATETIME NULL,
				[CreatedBy] NVARCHAR(50) NULL
				);

	INSERT INTO @TabAttachments(
				 [FileID]
				,[TempAttachmentID]
				,[FilePath]
				,[FileName]
				,[FileSize]
				,[NotificationEventID]
				,[CreatedOnUtc]
				,[CreatedBy]
	)
	(SELECT  inp.[FileID]
			, ta.[TempAttachmentID]
			, ta.[FilePath]
			, ta.[FileName]
			, ta.[FileSize]
			, ta.[NotificationEventID]
			, ta.[CreatedOnUtc]
			, ta.[CreatedBy]
	   FROM      @tmpAtt inp 
  LEFT JOIN      [TemporaryAttachments] ta 
         ON   ta.[FileID] = inp.[FileID])

	/* Check if exists Temp Files */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [TempAttachmentID] IS NULL)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_ATTACHMENT_NOT_EXISTS|Specified attachment does not exist.', 16, 1);
		RETURN;
	END

	/* Check if Temp Files already used */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [NotificationEventID] IS NOT NULL)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_USED_ATTACHMENT|Specified attachment has already been used.', 16, 1);
		RETURN;
	END

	/* Check if expired Temp Files */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE DATEADD(MI, @TempFilesExpireMinutes, [CreatedOnUtc]) < GETUTCDATE())
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_EXPIRED_ATTACHMENT|Specified attachment has expired.', 16, 1);
		RETURN;
	END

	/* Check Temp Files owner */
	IF EXISTS (SELECT TOP 1 * FROM @TabAttachments WHERE [CreatedBy] != @UserName)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_MISSING_ATTACHMENT_PERMISSIONS|You do not have permission to use specified attachment.', 16, 1);
		RETURN;
	END

	/* Check Mail size */
	IF ((SELECT SUM([FileSize]) FROM @TabAttachments) > @MaxMailSize)
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_EXCEEDED_MAIL_SIZE|The size of specified attachments exceed max mail size.', 16, 1);
		RETURN;
	END


	
	/* Compile Templates */
	DECLARE @Templates TABLE (
		[LanguageID] [int] NOT NULL,
		[UserLanguageID] [int] NULL,
		[ChannelID] [int] NOT NULL,
		[CertificationTypeID] [int] NOT NULL,
		[FormatID] [int] NOT NULL,
		[Sender] [varchar](255) NULL,
		[TemplateTitle] [nvarchar](1000) NULL,
		[TemplateContent] [nvarchar](max) NOT NULL,
		[BaseTemplatedContent] [nvarchar](max) NULL,
		[Attachments] [nvarchar](max) NOT NULL);

	DECLARE @masterID int, @masterContent nvarchar(max), @langID int, @userLangID int, @ntfID int, @channelID int, @certificationTypeID int, @formatID int, @title nvarchar(1000), @content nvarchar(max), @xmlAttachments nvarchar(max), @sender varchar(255);
	DECLARE notifications_cursor CURSOR FOR
		(SELECT  n.[NotificationID], n.[ChannelID], n.[CertificationTypeID], a.[LanguageID]
		   FROM  @Notifications n 
     INNER JOIN  (SELECT DISTINCT [ChannelID], [LanguageID] FROM @TabAddresses) a
			 ON a.[ChannelID] = n.[ChannelID]);
  
	OPEN notifications_cursor;
  
	FETCH NEXT FROM notifications_cursor INTO @ntfID, @channelID, @certificationTypeID, @userLangID
  
	WHILE @@FETCH_STATUS = 0
	BEGIN
		
		/* Validate if exists Template for current Channel */
		IF NOT EXISTS (SELECT [NotificationID]
				FROM [NotificationTemplates]
				WHERE [NotificationID] = @ntfID
				AND [ChannelID] = @channelID
				AND [StatusID] != 4 /* Deleted */)
		BEGIN
			CLOSE notifications_cursor;
			DEALLOCATE notifications_cursor;
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE|Notification Template does not exist.', 16, 1);
			RETURN;
		END


		/* Choosing Template... */
		IF (@userLangID != 0) AND EXISTS (
			SELECT [NotificationID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = @userLangID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		)
		BEGIN

			/* Template Exists for specified Language */
			SELECT
				@langID = [LanguageID],
				@formatID = [FormatID],
				@title = [TemplateTitle],
				@content = [TemplateContent],
				@masterID = [MasterTemplateID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = @userLangID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		END
		ELSE
		BEGIN

			/*  Language not specified
			 OR Language not exists
			 OR Template not exists for Language
			 CHOOSE first Template order by LanguageID (1- Default, 2- Italiano, etc.) 
			*/
			SELECT TOP 1
				@langID = [LanguageID],
				@formatID = [FormatID],
				@title = [TemplateTitle],
				@content = [TemplateContent],
				@masterID = [MasterTemplateID]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
			ORDER BY [LanguageID]
		END


		SET @masterContent = NULL;

		/* Include Mater Template for Non Push Notifications */
		IF (@channelID != 3 /* Push */ AND @masterID IS NOT NULL)
		BEGIN
			SELECT @masterContent = [TemplateContent]
			  FROM [MasterTemplates] 
			 WHERE [MasterTemplateID] = @masterID 
			   AND [StatusID] != 4 /* Deleted */

			IF (@masterContent IS NULL)
			BEGIN
				CLOSE notifications_cursor;
				DEALLOCATE notifications_cursor;
				RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
				RETURN;
			END
		END


		/* For Push Notifications include Default Template instead of MasterTemplate */
		IF (@channelID = 3 /* Push */ AND @langID != 1 /* Default */)
		BEGIN
			SELECT
				@masterContent = [TemplateContent]
			FROM [NotificationTemplates]
			WHERE [NotificationID] = @ntfID
			AND [LanguageID] = 1 /* Default */
			AND [ChannelID] = @channelID
			AND [StatusID] != 4 /* Deleted */
		END

		/*
		Get SentAttachment XML for SentAttachmentsCollection object
		(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev3/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/SentAttachmentsCollection.cs)
		*/
		SELECT @xmlAttachments = (
			SELECT TOP 1 (
				SELECT  [SentAttachmentType] /* 0 = Stored */
					   ,[FilePath]
					   ,[FileName]
				  FROM (
							SELECT  0 AS [SentAttachmentType] /* 0 = Stored */
								   ,[AttachmentPath] AS [FilePath]
								   ,'' AS [FileName]
							  FROM  [NotificationTemplateAttachments]
							 WHERE  [NotificationID] = @ntfID 
							   AND  [LanguageID] = @langID
							   AND  [ChannelID] = @channelID
					     UNION ALL
							SELECT  1 AS [SentAttachmentType] /* 1 = Temp */
								   ,[FilePath]
								   ,[FileName]
							  FROM  @TabAttachments
					  ) AS attachs
				FOR XML PATH('SentAttachment'), TYPE
			) FOR XML PATH('Items'), ROOT('SentAttachmentsCollection')
		);



		/* Calculate Sender */


		-- Calculate sender by notification and language
		IF(@SenderCustom IS NOT NULL)
			SET @sender = @SenderCustom;

		IF(@sender is null)
			SELECT @sender = ns.Sender FROM NotificationSenders ns
			INNER JOIN Notifications n ON ns.NotificationID = n.NotificationID
			INNER JOIN ServiceTypeProviders stp ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			where ns.[NotificationID] = @ntfID and ns.LanguageID = @languageID 

		-- Calculate sender by notification and default language
		IF(@sender is null)
			SELECT @sender = ns.Sender FROM NotificationSenders ns 
			INNER JOIN Notifications n ON ns.NotificationID = n.NotificationID
			INNER JOIN ServiceTypeProviders stp ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			where ns.[NotificationID] = @ntfID and ns.LanguageID = 1 
			
		-- Calculate sender by serviceTypeProvider and language
		IF(@sender is null)
		BEGIN
			SELECT @sender = stps.Sender FROM ServiceTypeProviders stp
			INNER JOIN Notifications n ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN ServiceTypeProviderSenders stps ON stp.ServiceTypeProviderID = stps.ServiceTypeProviderID 
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			WHERE n.NotificationID = @ntfID AND n.ServiceTypeID = @ServiceTypeID 
			AND pt.[ChannelID] = @channelID 
			AND stps.LanguageID = @languageID
		END
		
		-- Calculate sender by serviceTypeProvider and default language
		IF(@sender is null)
		BEGIN
			SELECT @sender = Sender FROM ServiceTypeProviders stp
			INNER JOIN Notifications n ON stp.ServiceTypeID = n.ServiceTypeID
			INNER JOIN [DeliveryProviders] p ON p.[ProviderID] = stp.[ProviderID] AND p.[CertificationTypeID] = n.[CertificationTypeID]
			INNER JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = p.[ProviderTypeID]
			WHERE n.NotificationID = @ntfID AND n.ServiceTypeID = @ServiceTypeID AND pt.[ChannelID] = @channelID 
		END


		INSERT INTO @Templates([LanguageID], [UserLanguageID], [ChannelID], [CertificationTypeID], [FormatID], [Sender], [TemplateTitle], [TemplateContent], [BaseTemplatedContent], [Attachments])
		VALUES (@langID, @userLangID, @channelID, @certificationTypeID, @formatID, @sender, @title, @content, @masterContent, @xmlAttachments)


		FETCH NEXT FROM notifications_cursor INTO @ntfID, @channelID, @certificationTypeID, @userLangID
	END
	CLOSE notifications_cursor;
	DEALLOCATE notifications_cursor;



	/* Start Inserting */
	BEGIN TRANSACTION

	BEGIN TRY
		
		DECLARE @now DATETIME = GETUTCDATE()

		/* Insert Notification Event */
		INSERT INTO [NotificationEvents]
           ([ServiceTypeCode]
           ,[NotificationTypeCode]
           ,[Priority]
           ,[QueueID]
           ,[MaxRetries]
           ,[CompanyID]
           ,[CustomerID]
           ,[OrderID]
           ,[ServiceID]
		   ,[ContractCode]
		   ,[UniqueContextCode]
		   ,[CustomInfo]
           ,[CreatedOnUtc]
           ,[CreatedBy]
		   ,[LanguageIsoCode])
		(SELECT
            @ServiceTypeCode
           ,@NotificationTypeCode
           ,n.[Priority]
           ,n.[QueueID]
           ,n.[MaxRetries]
           ,@CompanyID
           ,@CustomerID
           ,@OrderID
           ,@ServiceID
		   ,@ContractCode
		   ,@UniqueContextCode
		   ,@CustomInfo
           ,@now
           ,@UserName
		   ,@LanguageIsoCode
		FROM [Notifications] n
		WHERE n.[NotificationID] = (
			/* Use Priority and MaxRetries of selected ServiceType */
			SELECT TOP 1 [NotificationID] FROM @Notifications ORDER BY [ServiceTypeID] DESC
			)
		)


		/* Outputs */
		SELECT @NotificationEventID = SCOPE_IDENTITY()
		SELECT @Priority = [Priority] FROM [NotificationEvents] WHERE [NotificationEventID] = @NotificationEventID
		SELECT @QueueID = [QueueID] FROM [NotificationEvents] WHERE [NotificationEventID] = @NotificationEventID


		/* Insert Event Parameters */
		INSERT INTO [NotificationEventParameters]
           ([NotificationEventID]
           ,[ParameterName]
           ,[ParameterValue]
		   ,[ParameterTypeID]
           ,[ToObfuscate]
           ,[CreatedOnUtc]
           ,[CreatedBy])
		(SELECT DISTINCT
            @NotificationEventID
           ,[ParameterName]
           ,[ParamValue]
		   ,[ParameterTypeID]
           ,[ToObfuscate]
           ,@now
           ,@UserName
		FROM @paramTemp)



		/* Insert precompiled Templates into DeliveryData */
		INSERT INTO [DeliveryData]
           ([NotificationEventID]
           ,[StatusID]
           ,[ChannelID]
		   ,[CertificationTypeID]
           ,[FormatID]
           ,[LanguageID]
           ,[Sender]
           ,[Recipient]
           ,[NotRenderedTemplatedTitle]
           ,[NotRenderedTemplatedContent]
		   ,[BaseTemplatedContent]
           ,[Attachments]
           ,[Retries]
           ,[ParentMessageID]
           ,[CreatedOnUtc]
           ,[CreatedBy],
            [ReplyTo])
		(SELECT
            @NotificationEventID
           ,1 --Queued
           ,t.[ChannelID]
		   ,t.[CertificationTypeID]
           ,t.[FormatID]
           ,t.[LanguageID]
           ,t.[Sender]
           ,a.[Address]
           ,t.[TemplateTitle]
           ,t.[TemplateContent]
		   ,t.[BaseTemplatedContent]
           ,t.[Attachments]
           ,0 --Retries
           ,0 --ParentMessageID
           ,@now
           ,@UserName,
		   @ReplyTo
		FROM @TabAddresses a INNER JOIN @Templates t ON t.[ChannelID] = a.[ChannelID] AND t.[UserLanguageID] = a.[LanguageID])


		/* Mark Temp Attachments as used */
		UPDATE [TemporaryAttachments]
		   SET [NotificationEventID] = @NotificationEventID
		 WHERE [TempAttachmentID] IN (SELECT [TempAttachmentID] FROM @TabAttachments)

		
		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH


	/* Retrieve DeliveryData IDs */
	SELECT [DeliveryDataID], [ChannelID], [CertificationTypeID] FROM [DeliveryData] WITH(NOLOCK) WHERE [NotificationEventID] = @NotificationEventID

END
GO

---------------------------------------- USP_Notifications_PostNotification ---------------------------------------------------- 

ALTER PROCEDURE [dbo].[USP_Notifications_PostNotification]
	@ServiceTypeID INT,
	@NotificationTypeID INT,
	@Description NVARCHAR(255),
	@Priority INT,
	@QueueID INT = -1,
	@MaxRetries INT,
	@CertificationTypeID INT,
	@Senders XML,
	@Parameters XML,

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0,

	@ID INT OUTPUT,
	@UpdatedReleases XML OUTPUT
AS
BEGIN
	
	DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50)
	SELECT @ServiceTypeCode = [ServiceTypeCode] FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID
	SELECT @NotificationTypeCode = [NotificationTypeCode] FROM [NotificationTypes] WHERE [NotificationTypeID] = @NotificationTypeID

	IF (@ServiceTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END
	
	IF (@NotificationTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END

	IF EXISTS(SELECT TOP 1 1 FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOTIFICATION_ALREADY_EXISTS|Notification already exists for the same service type and notification type.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [CertificationTypes] WHERE [CertificationTypeID] = @CertificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE|Certification type does not exist.', 16, 1);
		RETURN;
	END

	
	

	/* 
	Parsing @Parameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ParametersCollection.cs)
	*/
	DECLARE @Pars TABLE([ParameterName] VARCHAR(50), [ParameterTypeID] INT, [IsMandatory] BIT, [ToObfuscate] BIT, [Note] NVARCHAR(250))
	INSERT INTO @Pars ([ParameterName], [ParameterTypeID], [IsMandatory], [ToObfuscate], [Note])
	(SELECT
		UPPER(x.v.value('(ParameterName/text())[1]', 'varchar(50)')) [ParameterName],
		x.v.value('(ParameterTypeID/text())[1]', 'int') [ParameterTypeID],
		x.v.value('(IsMandatory/text())[1]', 'bit') [IsMandatory],
		x.v.value('(ToObfuscate/text())[1]', 'bit') [ToObfuscate],
		x.v.value('(Note/text())[1]', 'nvarchar(250)') [Note]
	FROM @Parameters.nodes('//ParametersCollection/Items/Parameter') x(v))


	IF EXISTS(SELECT p.[ParameterName] FROM @Pars p LEFT JOIN [ParameterTypes] pt ON p.[ParameterTypeID] = pt.[ParameterTypeID] WHERE pt.[ParameterTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PARAMETER_TYPE|One or more of specified parameter types does not exist.', 16, 1);
		RETURN;
	END


	

	/* 
	Parsing @Senders 
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev2/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/NotificationSendersCollection.cs)
	*/
	DECLARE @NotfSenders TABLE([ProviderTypeID] INT, [Sender] VARCHAR(255), [LanguageID] INT)
	INSERT INTO @NotfSenders ([ProviderTypeID], [Sender],[LanguageID])
	(SELECT
		x.v.value('(ProviderTypeID/text())[1]', 'int') [ProviderTypeID],
		x.v.value('(Sender/text())[1]', 'varchar(255)') [Sender],
		x.v.value('(LanguageID/text())[1]', 'int') [LanguageID]
	FROM @Senders.nodes('//NotificationSendersCollection/Items/NotificationSender') x(v))


	IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns LEFT JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = ns.[ProviderTypeID] WHERE pt.[ProviderTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN;
	END

	DECLARE @RunOldVersion BIT ;
	IF EXISTS (SELECT [LanguageID] from @NotfSenders WHERE LanguageID IS NULL)
		SET @RunOldVersion = 1;
	ELSE
		SET @RunOldVersion = 0;



	IF (@RunOldVersion = 1)
	BEGIN
-------------------------------- START RETRO-COMPATIBILITY ---------------------------
		UPDATE @NotfSenders SET LanguageID = 1 WHERE LanguageID IS NULL
		IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns
		GROUP BY ns.[ProviderTypeID]
		HAVING COUNT(ns.[Sender]) > 1)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SENDER_DUPLICATE|You can specify only one Sender for Delivery Provider Type.', 16, 1);
			RETURN;
		END
		
--------------------------------  END RETRO-COMPATIBILITY  ---------------------------
	END
	ELSE
	BEGIN
		DECLARE @MaxRecurrence INT;
		SELECT @MaxRecurrence = Max(RecurrenceSendersTable.Recurrence) 
		FROM (
			SELECT ns.[ProviderTypeID], ns.[LanguageID],COUNT(1) as [Recurrence] 
			FROM @NotfSenders ns
			GROUP BY ns.[ProviderTypeID], ns.[LanguageID]
			) RecurrenceSendersTable 

		IF(@MaxRecurrence > 1)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_PROVIDER_SENDER_DUPLICATE|You can specify only one Sender for Delivery Provider Type and Language.', 16, 1);
			RETURN;
		END
	END
	
	


	
	BEGIN TRANSACTION

	BEGIN TRY
		
		DECLARE @now DATETIME = GETUTCDATE()
				
-------------------------------- START RETRO-COMPATIBILITY ---------------------------
		IF (@QueueID = -1)
		BEGIN
			IF(@Priority = 1)
				SET @QueueID = 3
			IF(@Priority = 2)
				SET @QueueID = 2
			IF(@Priority = 3)
				SET @QueueID = 1
		END
		
		IF(@Priority IS NULL OR @Priority = 0)
		BEGIN
			IF(@QueueID = 1)
				SET @Priority = 3
			IF(@QueueID = 2)
				SET @Priority = 2
			IF(@QueueID = 3)
				SET @Priority = 1
		END
			
--------------------------------  END RETRO-COMPATIBILITY  ---------------------------
				
				
		INSERT INTO [Notifications] ([ServiceTypeID], [NotificationTypeID], [Description], [QueueID],[Priority], [MaxRetries], [CertificationTypeID], [CreatedBy], [CreatedOnUtc])
			 VALUES (@ServiceTypeID, @NotificationTypeID, @Description, @QueueID, @Priority, @MaxRetries, @CertificationTypeID, @UserName, @now)

		SELECT @ID = SCOPE_IDENTITY()



		INSERT INTO [NotificationSenders]
				   ([NotificationID]
				   ,[ProviderTypeID]
				   ,[Sender]
				   ,[LanguageID]
				   ,[CreatedOnUtc]
				   ,[CreatedBy])
			 SELECT
					@ID
				   ,ns.[ProviderTypeID]
				   ,ns.[Sender]
				   ,ns.[LanguageID]
				   ,@now
				   ,@UserName
			FROM @NotfSenders ns



		INSERT INTO [Parameters]
			([NotificationID]
			,[ParameterName]
			,[ParameterTypeID]
			,[IsMandatory]
			,[ToObfuscate]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[Note])
		 SELECT 
			 @ID
			,[ParameterName]
			,[ParameterTypeID]
			,[IsMandatory]
			,[ToObfuscate]
			,@now
			,@UserName
			,[Note]
		 FROM @Pars


		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetActiveReleasesXML](@ServiceTypeCode,@NotificationTypeCode);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO
---------------------------------------- USP_Notifications_PutNotification ---------------------------------------------------- 

ALTER PROCEDURE [dbo].[USP_Notifications_PutNotification]
	@NotificationID INT,
	@ServiceTypeID INT,
	@NotificationTypeID INT,
	@Description NVARCHAR(255),
	@Priority INT,
	@MaxRetries INT,
	@CertificationTypeID INT,
	@Senders XML,
	@Parameters XML,

	@UserName NVARCHAR(50),
	@CheckScope BIT = 0,

	@UpdatedReleases XML OUTPUT,
	@QueueID INT = -1
AS
BEGIN

	DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50)
	SELECT @ServiceTypeCode = [ServiceTypeCode] FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID
	SELECT @NotificationTypeCode = [NotificationTypeCode] FROM [NotificationTypes] WHERE [NotificationTypeID] = @NotificationTypeID
	
	IF NOT EXISTS(SELECT TOP 1 1 FROM [Notifications] WHERE [NotificationID] = @NotificationID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION|Notification does not exist.', 16, 1);
		RETURN;
	END

	IF (@ServiceTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_SERVICE_TYPE|Service type does not exist.', 16, 1);
		RETURN;
	END
	
	IF (@NotificationTypeCode IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TYPE|Notification type does not exist.', 16, 1);
		RETURN;
	END

	IF(@CheckScope = 1)
	BEGIN
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END

	IF EXISTS(SELECT TOP 1 1 FROM [Notifications] WHERE NotificationID != @NotificationID AND [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NOTIFICATION_ALREADY_EXISTS|Notification already exists for the same service type and notification type.', 16, 1);
		RETURN;
	END

	IF NOT EXISTS(SELECT TOP 1 1 FROM [CertificationTypes] WHERE [CertificationTypeID] = @CertificationTypeID)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CERTIFICATION_TYPE|Certification type does not exist.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Parameters 
	(See http://svn.ad.aruba.it/svn/aruba/branches/Notifications_Rev1/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/ParametersCollection.cs)
	*/
	DECLARE @Pars TABLE([ParameterName] VARCHAR(50), [ParameterTypeID] INT, [IsMandatory] BIT, [ToObfuscate] BIT, [Note] NVARCHAR(250))
	INSERT INTO @Pars ([ParameterName], [ParameterTypeID], [IsMandatory], [ToObfuscate], [Note])
	(SELECT
		UPPER(x.v.value('(ParameterName/text())[1]', 'varchar(50)')) [ParameterName],
		x.v.value('(ParameterTypeID/text())[1]', 'int') [ParameterTypeID],
		x.v.value('(IsMandatory/text())[1]', 'bit') [IsMandatory],
		x.v.value('(ToObfuscate/text())[1]', 'bit') [ToObfuscate],
		x.v.value('(Note/text())[1]', 'nvarchar(250)') [Note]
	FROM @Parameters.nodes('//ParametersCollection/Items/Parameter') x(v))


	IF EXISTS(SELECT p.[ParameterName] FROM @Pars p LEFT JOIN [ParameterTypes] pt ON p.[ParameterTypeID] = pt.[ParameterTypeID] WHERE pt.[ParameterTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_PARAMETER_TYPE|One or more of specified parameter types does not exist.', 16, 1);
		RETURN;
	END


	/* 
	Parsing @Senders 
	(See http://svn.ad.aruba.it/svn/aruba/branches/NotificationsV2_Rev2/OneArchitecture/Interfaces/Aruba.Interfaces.Notifications.Model/XMLParameters/NotificationSendersCollection.cs)
	*/
	DECLARE @NotfSenders TABLE([ProviderTypeID] INT, [Sender] VARCHAR(255), [LanguageID] INT)
	INSERT INTO @NotfSenders ([ProviderTypeID], [Sender],[LanguageID])
	(SELECT
		x.v.value('(ProviderTypeID/text())[1]', 'int') [ProviderTypeID],
		x.v.value('(Sender/text())[1]', 'varchar(255)') [Sender],
		x.v.value('(LanguageID/text())[1]', 'int') [LanguageID]
	FROM @Senders.nodes('//NotificationSendersCollection/Items/NotificationSender') x(v))


	IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns LEFT JOIN [DeliveryProviderTypes] pt ON pt.[ProviderTypeID] = ns.[ProviderTypeID] WHERE pt.[ProviderTypeID] IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_DELIVERY_PROVIDER_TYPE|Delivery provider type does not exist.', 16, 1);
		RETURN;
	END

	DECLARE @RunOldVersion BIT ;
	IF EXISTS (SELECT [LanguageID] from @NotfSenders WHERE LanguageID IS NULL)
		SET @RunOldVersion = 1;
	ELSE
		SET @RunOldVersion = 0;

	IF (@RunOldVersion = 1)
	BEGIN
-------------------------------- START RETRO-COMPATIBILITY ---------------------------

		UPDATE @NotfSenders SET LanguageID = 1 WHERE LanguageID IS NULL
		IF EXISTS(SELECT ns.[ProviderTypeID] FROM @NotfSenders ns
		GROUP BY ns.[ProviderTypeID]
		HAVING COUNT(ns.[Sender]) > 1)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_SENDER_DUPLICATE|You can specify only one Sender for Delivery Provider Type.', 16, 1);
			RETURN;
		END
		
--------------------------------  END RETRO-COMPATIBILITY  ---------------------------
	END
	ELSE
	BEGIN
		DECLARE @MaxRecurrence INT;
		SELECT @MaxRecurrence = Max(RecurrenceSendersTable.Recurrence) 
		FROM (
			SELECT ns.[ProviderTypeID], ns.[LanguageID],COUNT(1) as [Recurrence] 
			FROM @NotfSenders ns
			GROUP BY ns.[ProviderTypeID], ns.[LanguageID]
			) RecurrenceSendersTable 

		IF(@MaxRecurrence > 1)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_PROVIDER_SENDER_DUPLICATE|You can specify only one Sender for Delivery Provider Type and Language.', 16, 1);
			RETURN;
		END
	END

	
	BEGIN TRANSACTION

	BEGIN TRY
		DECLARE @now DATETIME = GETUTCDATE()
		
-------------------------------- START RETRO-COMPATIBILITY ---------------------------
		IF (@QueueID = -1)
			BEGIN
			IF(@Priority = 1)
				SET @QueueID = 3
			IF(@Priority = 2)
				SET @QueueID = 2
			IF(@Priority = 3)
				SET @QueueID = 1
		END
		
		IF(@Priority IS NULL OR @Priority = 0)
			BEGIN
			IF(@QueueID = 1)
				SET @Priority = 3
			IF(@QueueID = 2)
				SET @Priority = 2
			IF(@QueueID = 3)
				SET @Priority = 1
		END
			
--------------------------------  END RETRO-COMPATIBILITY  ---------------------------
		
		
		/* UPDATE Notification */
		UPDATE [Notifications]
		   SET [ServiceTypeID] = @ServiceTypeID
		      ,[NotificationTypeID] = @NotificationTypeID
		      ,[Description] = @Description
		      ,[Priority] = @Priority
		      ,[QueueID] = @QueueID
		      ,[MaxRetries] = @MaxRetries
			  ,[CertificationTypeID] = @CertificationTypeID
		      ,[ModifiedOnUtc] = @now
		      ,[ModifiedBy] = @UserName
		 WHERE [NotificationID] = @NotificationID


		 IF(@RunOldVersion = 1)
		 BEGIN
-------------------------------- START RETRO-COMPATIBILITY ---------------------------
			 /* Remove missing Senders */
			DELETE [NotificationSenders]
			 WHERE [NotificationID] = @NotificationID 
			   AND [ProviderTypeID] NOT IN (SELECT [ProviderTypeID] FROM @NotfSenders)
			   

			   /* Update changed Senders */
			UPDATE existingSender
			   SET [Sender] = ns.[Sender]
				  ,[ModifiedBy] = @UserName
				  ,[ModifiedOnUtc] = @now
			  FROM [NotificationSenders] existingSender
			INNER JOIN @NotfSenders ns
				ON existingSender.[NotificationID] = @NotificationID AND existingSender.[ProviderTypeID] = ns.[ProviderTypeID]
			 WHERE existingSender.[Sender] != ns.[Sender]


			/* Insert New Senders */
			INSERT INTO [NotificationSenders]
					   ([NotificationID]
					   ,[ProviderTypeID]
					   ,[Sender]
					   ,[CreatedOnUtc]
					   ,[CreatedBy])
				 SELECT
						@NotificationID
					   ,ns.[ProviderTypeID]
					   ,ns.[Sender]
					   ,@now
					   ,@UserName
				FROM @NotfSenders ns
				WHERE NOT EXISTS (SELECT *
							FROM [NotificationSenders]
							WHERE [NotificationID] = @NotificationID 
							AND [ProviderTypeID] = ns.[ProviderTypeID])

--------------------------------  END RETRO-COMPATIBILITY  ---------------------------
		END
		ELSE
		BEGIN
			/* Remove missing Senders */
		 	DELETE [NotificationSenders]
			WHERE [NotificationSenderID] in(
				SELECT ns.[NotificationSenderID] from [NotificationSenders] ns
				inner join (
					SELECT [NotificationID],[ProviderTypeID],[LanguageID] FROM [NotificationSenders]
					WHERE [NotificationID] = @NotificationID 
					EXCEPT 
					SELECT @NotificationID,[ProviderTypeID],[LanguageID] FROM @NotfSenders
					) ts
					on ns.NotificationID = ts.NotificationID 
					and ns.ProviderTypeID = ts.ProviderTypeID
					and ns.LanguageID = ts.LanguageID
				)

			/* Update changed Senders */
			UPDATE existingSender
				SET [Sender] = ns.[Sender]
					,[ModifiedBy] = @UserName
					,[ModifiedOnUtc] = @now
				FROM [NotificationSenders] existingSender
			INNER JOIN @NotfSenders ns
					ON existingSender.[NotificationID] = @NotificationID 
					AND existingSender.[ProviderTypeID] = ns.[ProviderTypeID] 
					AND existingSender.[LanguageID] = ns.[LanguageID]
					WHERE existingSender.[Sender] != ns.[Sender]


			/* Insert New Senders */
			INSERT INTO [NotificationSenders]
						([NotificationID]
						,[ProviderTypeID]
						,[Sender]
						,[CreatedOnUtc]
						,[CreatedBy]
						,[LanguageID])
					SELECT
						@NotificationID
						,ns.[ProviderTypeID]
						,ns.[Sender]
						,@now
						,@UserName
						,ns.[LanguageID]
				FROM @NotfSenders ns
				WHERE NOT EXISTS (SELECT *
							FROM [NotificationSenders]
							WHERE [NotificationID] = @NotificationID 
							AND [ProviderTypeID] = ns.[ProviderTypeID]
							AND [LanguageID] = ns.[LanguageID])

			END



		


		/* Remove missing Parameters */
		DELETE [Parameters] 
		 WHERE [NotificationID] = @NotificationID 
		   AND [ParameterName] NOT IN (SELECT [ParameterName] FROM @Pars)


		/* Update changed Parameters */
		UPDATE existingParam
		   SET [IsMandatory] = p.[IsMandatory]
		      ,[ToObfuscate] = p.[ToObfuscate]
		      ,[ParameterTypeID] = p.[ParameterTypeID]
			  ,[Note] = p.[Note]
		      ,[ModifiedBy] = @UserName
		      ,[ModifiedOnUtc] = @now
		  FROM [Parameters] existingParam
    INNER JOIN @Pars p
	        ON existingParam.[NotificationID] = @NotificationID AND existingParam.[ParameterName] = p.[ParameterName]
		 WHERE existingParam.[ParameterTypeID] != p.[ParameterTypeID]
			OR existingParam.[IsMandatory] != p.[IsMandatory]
			OR existingParam.[ToObfuscate] != p.[ToObfuscate]
			OR ISNULL(existingParam.[Note], '') != p.[Note]


		/* Insert New Parameters */
		INSERT INTO [Parameters]
			       ([NotificationID]
			       ,[ParameterName]
			       ,[ParameterTypeID]
			       ,[IsMandatory]
				   ,[ToObfuscate]
			       ,[CreatedOnUtc]
			       ,[CreatedBy]
				   ,[Note])
		     SELECT @NotificationID
			       ,p.[ParameterName]
			       ,p.[ParameterTypeID]
			       ,p.[IsMandatory]
				   ,p.[ToObfuscate]
			       ,@now
			       ,@UserName
				   ,p.[Note]
		       FROM @Pars p
		      WHERE NOT EXISTS (SELECT *
						FROM [Parameters]
						WHERE [NotificationID] = @NotificationID 
						AND [ParameterName] = p.[ParameterName])

		
		/* Update Active Releases to Developing Status */
		SELECT @UpdatedReleases = [dbo].[FN_Notifications_GetActiveReleasesXML](@ServiceTypeCode,@NotificationTypeCode);
		EXEC [dbo].[USP_Notifications_SetDevelopingReleases] @UserName, @UpdatedReleases OUTPUT;


		COMMIT TRANSACTION

	END TRY
	BEGIN CATCH

		ROLLBACK TRANSACTION

		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END
GO


------------ FIX OLD IDENTITY on QueueID  ------------ 



DECLARE @IsIdentity int = columnproperty(object_id('Queue'),'QueueID','IsIdentity') 
IF (@IsIdentity = 1)
BEGIN
	print 'Dropping IDentity property'
	print 'Creating new column QueueID_temp'
	-- Create new column that will replace the actual QueueID
	ALTER Table dbo.[Queue] ADD QueueID_temp INT;
	print 'Updating new column QueueID_temp'
	
	DECLARE @SQLUpdateColumn VARCHAR(200)
	SET @SQLUpdateColumn = 'Update dbo.[Queue] set [QueueID_temp] = [QueueID]'
	EXEC(@SQLUpdateColumn);
	
	-- Drop constraint on other tables
	IF EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME ='FK_Notifications_Queue')
		ALTER TABLE [Notifications] DROP CONSTRAINT FK_Notifications_Queue;
	IF EXISTS (SELECT *  FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_NAME ='FK_NotificationEvents_Queue')
		ALTER TABLE [NotificationEvents] DROP CONSTRAINT FK_NotificationEvents_Queue;
		
	-- Drop constraint PRIMARY KEY
	DECLARE @constraintName varchar(200);
	SELECT @constraintName = name FROM sys.key_constraints  WHERE type = 'PK' AND OBJECT_NAME(parent_object_id) = N'Queue';
	
	IF(@constraintName IS NOT NULL)
	BEGIN
		DECLARE @SQL VARCHAR(200)
		SET @SQL = 'ALTER TABLE [Queue] DROP CONSTRAINT |ConstraintName| '
		SET @SQL = REPLACE(@SQL, '|ConstraintName|', ( @constraintName))
		EXEC(@SQL)
	END
	-- Renaming column
	Alter Table [Queue] Drop COLUMN QueueID
	EXEC sp_RENAME 'Queue.QueueID_temp' , 'QueueID', 'COLUMN';
	-- Add dropped constraints
	ALTER TABLE [Queue] ALTER COLUMN [QueueID] INT NOT NULL 
	Alter TABLE [Queue] ADD PRIMARY KEY (QueueID)
	ALTER TABLE [NOTIFICATIONS] ADD CONSTRAINT [FK_Notifications_Queue] FOREIGN KEY([QueueID]) REFERENCES [dbo].[Queue] ([QueueID])
	ALTER TABLE [NOTIFICATIONEVENTS] ADD CONSTRAINT [FK_NotificationEvents_Queue] FOREIGN KEY([QueueID]) REFERENCES [dbo].[Queue] ([QueueID])

END






COMMIT
GO

