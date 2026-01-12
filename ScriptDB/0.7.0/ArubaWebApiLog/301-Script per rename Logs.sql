USE [ArubaWebApiLog]
BEGIN TRY
	BEGIN TRANSACTION
		
		DECLARE	@OldTable as varchar(50)
		DECLARE	@NewTable as varchar(50)
		DECLARE @ScriptRename as nvarchar(500)
		DECLARE @ScriptCreateSyn as nvarchar(500)
		DECLARE @IsChanged as bit = 0
		
		DECLARE log_tables_cursor CURSOR FOR 
		 SELECT name oldname,SUBSTRING(name,0,16)+RIGHT(REPLICATE('0', 2) + SUBSTRING(name,16,1), 2) newname 
		   FROM sys.tables 
		  WHERE name like 'WebApiLog_%'
		    and LEN(RTRIM(SUBSTRING(name,CHARINDEX('_',name)+1,10)))<7
		  ORDER BY SUBSTRING(name,CHARINDEX('_',name)+1,10) desc;	
		  		
		OPEN log_tables_cursor
		FETCH NEXT FROM log_tables_cursor 
		INTO @OldTable,@NewTable	
		
		WHILE @@FETCH_STATUS = 0
		BEGIN
			SET @ScriptRename = N'sp_rename '''+@OldTable+''', '''+@NewTable+''''
			PRINT @ScriptRename
			--Execute script to rename table
			exec sp_executesql @ScriptRename	
			
			SET @IsChanged = 1
			FETCH NEXT FROM log_tables_cursor INTO @OldTable,@NewTable	 	    	    	    
		END 				
		CLOSE log_tables_cursor;
		DEALLOCATE log_tables_cursor;						
		
		IF @IsChanged=1 
		BEGIN		
			declare @LastTable as varchar(50)
			 SELECT top 1 @LastTable=name
			   FROM sys.tables 
			  WHERE name like 'WebApiLog_%'		    
			  ORDER BY SUBSTRING(name,CHARINDEX('_',name)+1,10) desc;	
		  
			SET @ScriptCreateSyn ='IF EXISTS (SELECT name FROM SYS.SYNONYMS WHERE name = ''WebApiLog'')
						DROP SYNONYM [dbo].[WebApiLog]
				
						CREATE SYNONYM [dbo].[WebApiLog] FOR [dbo].['+@LastTable+']
				'
			
			----Execute script to create synonym
			PRINT @ScriptCreateSyn
			exec sp_executesql @ScriptCreateSyn
			
			exec JobArchiveWebApiLog
		END 
	COMMIT TRANSACTION
END TRY

BEGIN CATCH
	ROLLBACK TRANSACTION
	
	CLOSE log_tables_cursor;
	DEALLOCATE log_tables_cursor;	
	
	DECLARE @ErrorMessage NVARCHAR(4000)
	DECLARE @ErrorSeverity INT
	DECLARE @ErrorState INT

	SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE()
	
	RAISERROR (@ErrorMessage,@ErrorSeverity,@ErrorState)
END CATCH