USE [ArubaWebApiLog]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[JobArchiveWebApiLog]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[JobArchiveWebApiLog] AS' 
END
GO


ALTER PROCEDURE [dbo].[JobArchiveWebApiLog]	
AS
BEGIN
	--Parameters
	DECLARE @SynonymName varchar(50) = 'WebApiLog'
	DECLARE @MountlyViewName nvarchar(20) = 'WebApiLog_Mounth'
	DECLARE @StepIncrementfromLastLogId int = 100
	
	BEGIN TRY
		BEGIN TRANSACTION
			
			--------------------------------------------------------------------
			---------------Create new Weekly table------------------------------
			--------------------------------------------------------------------
			
			--Get the last LogID
			DECLARE @LastTable nvarchar(20)

			SELECT top 1 @LastTable=name
				   FROM sys.tables 
				  WHERE name like 'WebApiLog_%'
				  ORDER BY SUBSTRING(name,CHARINDEX('_',name)+1,10) desc

			DECLARE @LastIdQuery nvarchar(max) = 'select @LastIdOUT=isnull(max(LogId),0)+1 from '
			DECLARE @LastId int = 0
			DECLARE @ParmDefinition NVARCHAR(500) = N'@LastIdOUT int OUTPUT'
				  
			SET @LastIdQuery = @LastIdQuery+@LastTable
			exec sp_executesql @LastIdQuery,@ParmDefinition,@LastIdOUT=@LastId OUTPUT
			SET @LastId = @LastId+@StepIncrementfromLastLogId
		
			DECLARE @DateTime datetime
			DECLARE @DateTimePart varchar(7)
			DECLARE @TableName varchar(50)
			DECLARE @sqlCommand nvarchar(3000)

			SELECT @DateTime = GETDATE()
			SELECT @DateTimePart = CONVERT(VARCHAR,DATEPART( YEAR, @DateTime))+'W'+RIGHT(REPLICATE('0', 2)+CONVERT(VARCHAR,DATEPART( WEEK, @DateTime)),2)

			SET @sqlCommand = ''
			SET @TableName = 'WebApiLog_' + @DateTimePart
			SET @sqlCommand = '
			IF NOT EXISTS(SELECT name FROM sys.tables WHERE name = '''+@TableName +''')
				BEGIN				
					CREATE TABLE [dbo].['+@TableName+'](
						[LogId] [int] IDENTITY('+CONVERT(VARCHAR(20),@LastId) +',1) NOT NULL,
						[LogDate] [datetime] NULL,
						[LogLevel] [varchar](50) NULL,
						[LogType] [varchar](50) NULL,
						[Request_Date] [datetime] NULL,
						[Request_RequestUri] [nvarchar](max) NULL,
						[Request_Controller] [varchar](255) NULL,
						[Request_Action] [varchar](255) NULL,
						[Request_Method] [varchar](255) NULL,
						[Request_QueryString] [nvarchar](max) NULL,
						[Request_Body] [nvarchar](max) NULL,
						[Request_ContextUsername] [varchar](255) NULL,
						[Request_CompanyID] [int] NULL,
						[Response_Date] [datetime] NULL,
						[Response_Success] [bit] NULL,
						[Response_ResultCode] [varchar](255) NULL,
						[Response_ResultMessage] [nvarchar](max) NULL,
						[Response_ExceptionMessage] [nvarchar](max) NULL,
						[Response_ValidationResultSummary] [nvarchar](max) NULL,
						[Response_MessageId] [int] NULL,
						[Response_Body] [nvarchar](max) NULL,
						[Response_HttpIsSuccessStatusCode] [bit] NULL,
						[Response_HttpStatusCode] [varchar](255) NULL,
						[Response_ContentType] [varchar](255) NULL,
						[Response_ContentLength] [int] NULL,
						[Request_ContentType] [varchar](255) NULL,
						[Request_ContentLength] [int] NULL,
						[Request_Headers] [nvarchar](max) NULL,
						[Request_IsAsync] [bit] NULL,
						[Request_ClientIP] [varchar](255) NULL,
						[Request_AppName] [varchar](255) NULL,
						[Request_SessionID] [varchar](255) NULL,
						[Request_RequestID] [varchar](255) NULL,
						[Request_Version] [varchar](255) NULL,
						[Response_IsAsync] [bit] NULL,
						[Response_Version] [varchar](255) NULL,
						[ServerIp] [varchar](255) NULL,
						[Thread] [varchar](255) NULL,
						[Logger] [varchar](255) NULL,
						[Message] [varchar](4000) NULL,
						[LogException] [nvarchar](max) NULL,
						[Request_CompanyCode] [varchar](255) NULL,
						[Request_ImpersonationLogin] [varchar](255) NULL,
						[IsDebug] [bit] NULL,
						[MsgProvider] [varchar](50) null,
						AuthCacheUsed bit null,
						AuthProvider varchar(50) null,
						AuthProviderLogin nvarchar(255) null,
					 CONSTRAINT [PK_'+@TableName+'] PRIMARY KEY CLUSTERED 
					(
						[LogId] ASC
					)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
					) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
				END
				'
			
			EXEC (@sqlCommand)

			SET @sqlCommand ='
			IF EXISTS (SELECT name FROM SYS.SYNONYMS WHERE name = '''+@SynonymName+''')
			DROP SYNONYM [dbo].['+@SynonymName+']
			
			CREATE SYNONYM [dbo].['+@SynonymName+'] FOR [dbo].['+@TableName+']
			'
			EXEC (@sqlCommand)
			
			
			-------------------------------------------------------------------------------
			------------------------Create the mounth view---------------------------------
			-------------------------------------------------------------------------------
			
				
			DECLARE @TableNameInMounth varchar(20)
			DECLARE @FirstTable bit = 1
			DECLARE @FirstField bit = 1
			DECLARE @SqlCreateView nvarchar(max)
			DECLARE @SqlGetFieldsInCommon nvarchar(max)
			DECLARE @SqlCreateViewFields nvarchar(max)
			DECLARE @FieldsList nvarchar(max) = ''
			DECLARE @FieldName nvarchar(max)
			DECLARE @Nr_Tables int = 0
			
			DECLARE log_tables_cursor CURSOR FOR 
			 SELECT top 4 name
			   FROM sys.tables 
			  WHERE name like 'WebApiLog_%'
			  ORDER BY SUBSTRING(name,CHARINDEX('_',name)+1,10) desc;
				
			SET @SqlCreateView = 'CREATE VIEW '+@MountlyViewName+' AS '
			SET @SqlGetFieldsInCommon = 'select a.name from (
							select name,MIN(column_id) column_id from sys.columns 
							 where object_id in ( '
			
			OPEN log_tables_cursor
			FETCH NEXT FROM log_tables_cursor 
			INTO @TableNameInMounth	
			
			WHILE @@FETCH_STATUS = 0
			BEGIN
				IF @FirstTable=1 
				begin
					SET @SqlCreateView = @SqlCreateView+'Select %fields% from '+@TableNameInMounth
					SET @SqlGetFieldsInCommon = @SqlGetFieldsInCommon+'object_id('''+@TableNameInMounth+''')'
					SET @FirstTable=0 	
				end
				ELSE
				begin
					SET @SqlCreateView = @SqlCreateView+' UNION ALL Select %fields% from '+@TableNameInMounth	
					SET @SqlGetFieldsInCommon = @SqlGetFieldsInCommon+',object_id('''+@TableNameInMounth+''')'
				end
				
				SET @Nr_Tables = @Nr_Tables+1
				
				FETCH NEXT FROM log_tables_cursor INTO @TableNameInMounth    	    	    	    
			END 
			
			SET @SqlGetFieldsInCommon = @SqlGetFieldsInCommon+') group by name having COUNT(*)='+CONVERT(VARCHAR(10),@Nr_Tables)+') a order by a.column_id'
			
			declare @sqlstatement nvarchar(max) = 'Declare fields_cursor CURSOR FOR '+@SqlGetFieldsInCommon
			
			exec sp_executesql @sqlstatement
			
			OPEN fields_cursor
			FETCH NEXT FROM fields_cursor
			INTO @FieldName

			WHILE @@FETCH_STATUS = 0
			BEGIN	
				
				IF @FirstField=1 
				begin
					SET @FieldsList = @FieldsList+@FieldName	
					SET @FirstField=0 	
				end
				ELSE
				begin
					SET @FieldsList = @FieldsList+','+@FieldName
				end
							
				FETCH NEXT FROM fields_cursor INTO @FieldName
			END
			CLOSE fields_cursor
			DEALLOCATE fields_cursor
			
			SET @SqlCreateView = replace(@SqlCreateView,'%fields%',@FieldsList)
			
			CLOSE log_tables_cursor;
			DEALLOCATE log_tables_cursor;
			
			DECLARE @ScriptDropView nvarchar(max) = 'DROP VIEW '+@MountlyViewName
			IF EXISTS (SELECT * FROM sys.objects WHERE type = 'V' AND  name = @MountlyViewName)
				exec sp_executesql @ScriptDropView
			
			exec sp_executesql @SqlCreateView						
			
		COMMIT
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION
		
		CLOSE log_tables_cursor;
		DEALLOCATE log_tables_cursor;
		CLOSE fields_cursor
		DEALLOCATE fields_cursor
		
		DECLARE @ErrorMessage NVARCHAR(4000)
		DECLARE @ErrorSeverity INT
		DECLARE @ErrorState INT

		SELECT @ErrorMessage = ERROR_MESSAGE(),
				@ErrorSeverity = ERROR_SEVERITY(),
				@ErrorState = ERROR_STATE()
		
		RAISERROR (@ErrorMessage,@ErrorSeverity,@ErrorState)
	END CATCH
END


GO


