USE [ArubaWebApiLog]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetSlowWebAPIs')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetSlowWebAPIs]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetSlowWebAPIs]
	@Hours INT,
	@MaxSec INT,
	@MaxAsyncSec INT,

	@SortBy NVARCHAR(50),
	@SortMode NVARCHAR(50),
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN

	DECLARE @NOW DATETIME = GETDATE()

	DECLARE @temp TABLE (
		[RowNum] INT PRIMARY KEY,
		[LogId] [int] NOT NULL,
		[LogDate] [datetime] NULL,
		[LogLevel] [varchar](50) NULL,
		[Request_Date] [datetime] NULL,
		[Request_Controller] [varchar](255) NULL,
		[Request_Action] [varchar](255) NULL,
		[Request_Method] [varchar](255) NULL,
		[Response_Date] [datetime] NULL,
		[Response_Success] [bit] NULL,
		[Response_ResultCode] [varchar](255) NULL,
		[Response_ResultMessage] [nvarchar](max) NULL,
		[Request_RequestID] [varchar](255) NULL,
		[Request_IsAsync] [bit] NULL
	)


	INSERT INTO @temp ([LogId],[LogDate],[LogLevel],[Request_Date],[Request_Controller],[Request_Action],[Request_Method]
		,[Response_Date],[Response_Success],[Response_ResultCode],[Response_ResultMessage],[Request_RequestID],[Request_IsAsync],[RowNum])
		SELECT
			 [LogId]
			,[LogDate]
			,[LogLevel]
			,[Request_Date]
			,[Request_Controller]
			,[Request_Action]
			,[Request_Method]
			,[Response_Date]
			,[Response_Success]
			,[Response_ResultCode]
			,[Response_ResultMessage]
			,[Request_RequestID]
			,[Request_IsAsync]
			,ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'LogId'						AND @SortMode = 'ASC' THEN [LogId]					 END ASC,
				CASE WHEN @SortBy = 'LogDate'					AND @SortMode = 'ASC' THEN [LogDate]				 END ASC,
				CASE WHEN @SortBy = 'LogLevel'					AND @SortMode = 'ASC' THEN [LogLevel]				 END ASC,
				CASE WHEN @SortBy = 'Request_Date'				AND @SortMode = 'ASC' THEN [Request_Date]            END ASC,
				CASE WHEN @SortBy = 'Request_Controller'		AND @SortMode = 'ASC' THEN [Request_Controller]      END ASC,
				CASE WHEN @SortBy = 'Request_Action'			AND @SortMode = 'ASC' THEN [Request_Action]          END ASC,
				CASE WHEN @SortBy = 'Request_Method'			AND @SortMode = 'ASC' THEN [Request_Method]          END ASC,
				CASE WHEN @SortBy = 'Response_Date'				AND @SortMode = 'ASC' THEN [Response_Date]           END ASC,
				CASE WHEN @SortBy = 'Response_Success'			AND @SortMode = 'ASC' THEN [Response_Success]        END ASC,
				CASE WHEN @SortBy = 'Response_ResultCode'		AND @SortMode = 'ASC' THEN [Response_ResultCode]     END ASC,
				CASE WHEN @SortBy = 'Response_ResultMessage'	AND @SortMode = 'ASC' THEN [Response_ResultMessage]  END ASC,
				CASE WHEN @SortBy = 'Request_RequestID'			AND @SortMode = 'ASC' THEN [Request_RequestID]		 END ASC,
				CASE WHEN @SortBy = 'Request_IsAsync'			AND @SortMode = 'ASC' THEN [Request_IsAsync]         END ASC,

				CASE WHEN @SortBy = 'LogId'						AND @SortMode = 'DESC' THEN [LogId]					 END DESC,
				CASE WHEN @SortBy = 'LogDate'					AND @SortMode = 'DESC' THEN [LogDate]				 END DESC,
				CASE WHEN @SortBy = 'LogLevel'					AND @SortMode = 'DESC' THEN [LogLevel]				 END DESC,
				CASE WHEN @SortBy = 'Request_Date'				AND @SortMode = 'DESC' THEN [Request_Date]           END DESC,
				CASE WHEN @SortBy = 'Request_Controller'		AND @SortMode = 'DESC' THEN [Request_Controller]     END DESC,
				CASE WHEN @SortBy = 'Request_Action'			AND @SortMode = 'DESC' THEN [Request_Action]         END DESC,
				CASE WHEN @SortBy = 'Request_Method'			AND @SortMode = 'DESC' THEN [Request_Method]         END DESC,
				CASE WHEN @SortBy = 'Response_Date'				AND @SortMode = 'DESC' THEN [Response_Date]          END DESC,
				CASE WHEN @SortBy = 'Response_Success'			AND @SortMode = 'DESC' THEN [Response_Success]       END DESC,
				CASE WHEN @SortBy = 'Response_ResultCode'		AND @SortMode = 'DESC' THEN [Response_ResultCode]    END DESC,
				CASE WHEN @SortBy = 'Response_ResultMessage'	AND @SortMode = 'DESC' THEN [Response_ResultMessage] END DESC,
				CASE WHEN @SortBy = 'Request_RequestID'			AND @SortMode = 'DESC' THEN [Request_RequestID]		 END DESC,
				CASE WHEN @SortBy = 'Request_IsAsync'			AND @SortMode = 'DESC' THEN [Request_IsAsync]        END DESC
			) AS RowNum
	
		FROM [WebApiLog] WITH(NOLOCK)
		WHERE
			[LogType] = 'RESPONSE' AND 
			[LogDate] >= DATEADD(HOUR, - @Hours, @NOW) AND
			(([Request_IsAsync] = 1 AND DATEDIFF(SECOND, [Request_Date] , [Response_Date]) >= @MaxAsyncSec)
			OR ([Request_IsAsync] != 1 AND DATEDIFF(SECOND, [Request_Date] , [Response_Date]) >= @MaxSec));


	SELECT
		[LogId],[LogDate],[LogLevel],[Request_Date],[Request_Controller],[Request_Action],[Request_Method]
		,[Response_Date],[Response_Success],[Response_ResultCode],[Response_ResultMessage],[Request_RequestID],[Request_IsAsync]
	FROM @temp
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
