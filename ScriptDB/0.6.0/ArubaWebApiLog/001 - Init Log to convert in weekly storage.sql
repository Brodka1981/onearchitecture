use [ArubaWebApiLog] 

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WebApiLog]') AND type in (N'U'))
BEGIN	
	DECLARE @TableName VARCHAR(50)
	SELECT @TableName = 'WebApiLog_'+CONVERT(VARCHAR,DATEPART( YEAR, GETDATE()))+'W'+CONVERT(VARCHAR,DATEPART( WEEK, GETDATE()))
	exec ('sp_rename ''WebApiLog'', '''+@TableName+'''')
	
	exec ('CREATE SYNONYM [dbo].[WebApiLog] FOR [dbo].['+@TableName+']')
	
	exec ('CREATE VIEW WebApiLog_Mounth as select * from '+@TableName)
END