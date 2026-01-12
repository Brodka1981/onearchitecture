USE [ArubaWebApiLog]
GO
/****** Object:  StoredProcedure [dbo].[JobArchiveWebApiLog]    Script Date: 02/09/2015 14:27:03 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

declare @tableName nvarchar(50)
declare @SqlScript nvarchar(3000)

DECLARE log_tables_cursor 
CURSOR FOR 
 SELECT top 4 name
   FROM sys.tables 
  WHERE name like 'WebApiLog_%'
  ORDER BY SUBSTRING(name,CHARINDEX('_',name)+1,10) desc;
  
  OPEN log_tables_cursor
  FETCH NEXT FROM log_tables_cursor 
  INTO @TableName	

  WHILE @@FETCH_STATUS = 0
  BEGIN
	
	if not exists(
		SELECT *
		  FROM INFORMATION_SCHEMA.COLUMNS
		 WHERE TABLE_NAME = @tableName
		   and Column_Name='MsgProvider')
	begin
		set @SqlScript = 'ALTER TABLE '+@tableName+' ADD MsgProvider varchar(50) null'
		EXEC sp_executesql @SqlScript
	end;
	
	FETCH NEXT FROM log_tables_cursor INTO @TableName    	    	    	    
  END;
  
  CLOSE log_tables_cursor;
  DEALLOCATE log_tables_cursor;
                		