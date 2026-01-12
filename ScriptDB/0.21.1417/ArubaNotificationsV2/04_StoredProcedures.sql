
SET XACT_ABORT ON
BEGIN TRAN

-- [USP_Notifications_GetNotification]
-- [USP_Notifications_GetNotifications]
-- [USP_Notifications_PostNotification]
-- [USP_Notifications_PutNotification]

---------------- START TRANSACTION -------------------
--------------------------------------  USP_Notifications_GetNotification ------------------------------------------------------------------------------------------------------------------

	DROP PROCEDURE [dbo].[USP_Notifications_GetNotification]
	GO
	CREATE PROCEDURE [dbo].[USP_Notifications_GetNotification]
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
		  , n.CategoryID
		  , c.CategoryCode
		  , c.[Description] as CategoryDescription
	  FROM    [Notifications] n
		INNER JOIN    [ServiceTypes] st
				ON st.[ServiceTypeID] = n.[ServiceTypeID]
		INNER JOIN    [NotificationTypes] nt
				ON nt.[NotificationTypeID] = n.[NotificationTypeID]
		INNER JOIN	  [Queue] q
				ON	n.[QueueID] = q.[QueueID] 
		INNER JOIN	  [Categories] c
				ON c.[CategoryID] = n.[CategoryID]
			 WHERE  n.[NotificationID] = @NotificationID

		END
		GO


-------------------------------------- USP_Notifications_GetNotifications ------------------------------------------------------------------------------------------------------------------
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotifications]
	GO
	CREATE PROCEDURE [dbo].[USP_Notifications_GetNotifications]
		@ServiceTypeID INT = NULL,
		@NotificationTypeID INT = NULL,
		@Contains NVARCHAR(MAX) = NULL,
		@CategoryID INT = NULL,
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
			[ModifiedBy] NVARCHAR(50) NULL,
			[CategoryID] INT NOT NULL,
			[CategoryCode] NVARCHAR(64) NOT NULL,
			[CategoryDescription] NVARCHAR(510) NOT NULL
		)

		INSERT INTO @temp ([NotificationID],[ServiceTypeID],[ServiceTypeCode],[NotificationTypeID],[NotificationTypeCode],[Description],[QueueID],[Priority],[MaxRetries],[CertificationTypeID],[ActiveReleases],[CreatedOnUtc],[CreatedBy],[ModifiedOnUtc],[ModifiedBy],[CategoryID],[CategoryCode],[CategoryDescription],[RowNum])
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
				, n.[CategoryID]
				, c.[CategoryCode]
				, c.[Description] as CategoryDescription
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
						CASE WHEN @SortBy = 'CategoryID'			AND @SortMode = 'ASC' THEN [n].[CategoryID]				 END ASC,
						CASE WHEN @SortBy = 'CategoryCode'			AND @SortMode = 'ASC' THEN [c].[CategoryCode]			 END ASC,
						CASE WHEN @SortBy = 'CategoryDescription'	AND @SortMode = 'ASC' THEN [c].[Description]			 END ASC,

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
						CASE WHEN @SortBy = 'ModifiedBy'			AND @SortMode = 'DESC' THEN [n].[ModifiedBy]			 END DESC,
						CASE WHEN @SortBy = 'CategoryID'			AND @SortMode = 'DESC' THEN [n].[CategoryID]			 END DESC,
						CASE WHEN @SortBy = 'CategoryCode'			AND @SortMode = 'DESC' THEN [c].[CategoryCode]			 END DESC,
						CASE WHEN @SortBy = 'CategoryDescription'	AND @SortMode = 'DESC' THEN [c].[Description]			 END DESC
					) AS RowNum
			FROM     [Notifications] n 
	  INNER JOIN     [ServiceTypes] st 
			  ON   n.[ServiceTypeID] = st.[ServiceTypeID]
	  INNER JOIN     [NotificationTypes] nt 
			  ON   n.[NotificationTypeID] = nt.[NotificationTypeID]
		INNER JOIN	  [Categories] c
				ON c.[CategoryID] = n.[CategoryID]
			WHERE
					 (@ServiceTypeID IS NULL OR [n].[ServiceTypeID] = @ServiceTypeID)
			  AND    (@NotificationTypeID IS NULL OR [n].[NotificationTypeID] = @NotificationTypeID)
			  AND    (@CategoryID IS NULL OR [n].[CategoryID] = @CategoryID)
			  AND    (@Contains IS NULL OR [n].[Description] LIKE '%' + @Contains + '%')
			  AND    (@CheckScope = 0 OR n.[ServiceTypeID] IN (SELECT [ServiceTypeID] FROM [ServiceTypeUsers] WHERE [Username] = @UserName))


		SELECT [NotificationID], [ServiceTypeID], [ServiceTypeCode], [NotificationTypeID], [NotificationTypeCode], [Description], 
				[Priority],[QueueID], [MaxRetries], [CertificationTypeID], [ActiveReleases], [CreatedOnUtc], [CreatedBy], [ModifiedOnUtc], [ModifiedBy], [CategoryID], [CategoryCode], [CategoryDescription]
		  FROM @temp
		 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		   AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

		SELECT @TotRec = COUNT(*) FROM @temp;

	END
	GO

---------------------------------------- USP_Notifications_PostNotification ---------------------------------------------------- 
	DROP PROCEDURE [dbo].[USP_Notifications_PostNotification]
	GO
	CREATE PROCEDURE [dbo].[USP_Notifications_PostNotification]
		@ServiceTypeID INT,
		@NotificationTypeID INT,
		@Description NVARCHAR(255),
		@Priority INT,
		@QueueID INT = -1,
		@MaxRetries INT,
		@CertificationTypeID INT,
		@Senders XML,
		@Parameters XML,
		@CategoryID INT = 9,

		@UserName NVARCHAR(50),
		@CheckScope BIT = 0,

		@ID INT OUTPUT,
		@UpdatedReleases XML OUTPUT
	AS
	BEGIN
		
		DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50), @CategoryCode VARCHAR(64)
		SELECT @ServiceTypeCode = [ServiceTypeCode] FROM [ServiceTypes] WHERE [ServiceTypeID] = @ServiceTypeID
		SELECT @NotificationTypeCode = [NotificationTypeCode] FROM [NotificationTypes] WHERE [NotificationTypeID] = @NotificationTypeID
		SELECT @CategoryCode = [CategoryCode] FROM Categories WHERE CategoryID = @CategoryID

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
		
		IF (@CategoryCode IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CATEGORY|Category does not exist.', 16, 1);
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
					
					
			INSERT INTO [Notifications] ([ServiceTypeID], [NotificationTypeID], [Description], [QueueID],[Priority], [MaxRetries], [CertificationTypeID], [CreatedBy], [CreatedOnUtc], [CategoryID])
				 VALUES (@ServiceTypeID, @NotificationTypeID, @Description, @QueueID, @Priority, @MaxRetries, @CertificationTypeID, @UserName, @now, @CategoryID)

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
	DROP PROCEDURE [dbo].[USP_Notifications_PutNotification]
	GO
	CREATE PROCEDURE [dbo].[USP_Notifications_PutNotification]
		@NotificationID INT,
		@ServiceTypeID INT,
		@NotificationTypeID INT,
		@Description NVARCHAR(255),
		@Priority INT,
		@MaxRetries INT,
		@CertificationTypeID INT,
		@Senders XML,
		@Parameters XML,
		@CategoryID INT = -1,

		@UserName NVARCHAR(50),
		@CheckScope BIT = 0,

		@UpdatedReleases XML OUTPUT,
		@QueueID INT = -1
	AS
	BEGIN

		DECLARE @ServiceTypeCode VARCHAR(50), @NotificationTypeCode VARCHAR(50), @CategoryCode VARCHAR(64)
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
		
		IF (@CategoryID = -1)
		BEGIN
			SELECT @CategoryID = CategoryID FROM Notifications WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID
		END

		SELECT @CategoryCode = [CategoryCode] FROM Categories WHERE CategoryID = @CategoryID
		IF (@CategoryCode IS NULL)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_CATEGORY|Category does not exist.', 16, 1);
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
				  ,[CategoryID] = @CategoryID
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
---------------- END TRANSACTION -------------------

GO
COMMIT TRAN
GO