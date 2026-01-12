SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetMessageQueueExecStats')
	DROP PROCEDURE dbo.[USP_Infrastructure_GetMessageQueueExecStats]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetMessageQueueExecStats]
	@MinuteDeltaTime int,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
AS
BEGIN
	DECLARE @stats TABLE (
		RowNum int PRIMARY KEY,
		WorkflowClassName varchar(250),
		CountRows int NULL,

		AvgQueueTime float NULL,
		MaxQueueTime float NULL,
		MinQueueTime float NULL,

		AvgExecutionTime float NULL,
		MaxExecutionTime float NULL,
		MinExecutionTime float NULL
	)

	IF @MinuteDeltaTime IS NULL BEGIN
		SELECT @MinuteDeltaTime = 60;
	END

	--
	-- NB. datediff(millisecond, date1, date2) don't work with large datetime diff values 
	-- MSS Exception Message is 'The datediff function resulted in an overflow. The number of dateparts separating two date/time instances is too large. Try to use datediff with a less precise datepart'
	--

	INSERT INTO @stats (WorkflowClassName, CountRows, AvgQueueTime, MaxQueueTime, MinQueueTime, AvgExecutionTime, MaxExecutionTime, MinExecutionTime, RowNum)
		SELECT WorkflowClassName AS WorkflowClassName, 
			COUNT(*) AS CountRows,
			(AVG(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) AS AvgQueueTime, 
			(MAX(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) AS MaxQueueTime, 
			(MIN(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) AS MinQueueTime, 
			(AVG(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) AS AvgExecutionTime, 
			(MAX(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) AS MaxExecutionTime, 
			(MIN(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) AS MinExecutionTime, 
		  ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'WorkflowClassName' AND @SortMode = 'ASC' THEN [WorkflowClassName] END ASC,
			CASE WHEN @SortBy = 'WorkflowClassName' AND @SortMode = 'DESC' THEN [WorkflowClassName] END DESC,
			CASE WHEN @SortBy = 'CountRows' AND @SortMode = 'ASC' THEN COUNT(*) END ASC,
			CASE WHEN @SortBy = 'CountRows' AND @SortMode = 'DESC' THEN COUNT(*) END DESC,
			CASE WHEN @SortBy = 'AvgQueueTime' AND @SortMode = 'ASC' THEN (AVG(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'AvgQueueTime' AND @SortMode = 'DESC' THEN (AVG(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MaxQueueTime' AND @SortMode = 'ASC' THEN (MAX(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MaxQueueTime' AND @SortMode = 'DESC' THEN (MAX(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MinQueueTime' AND @SortMode = 'ASC' THEN (MIN(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MinQueueTime' AND @SortMode = 'DESC' THEN (MIN(CONVERT(float, (endDate - InsertDate)) * 1000*60*60*24) / 1000) END DESC,

			CASE WHEN @SortBy = 'AvgExecutionTime' AND @SortMode = 'ASC' THEN (AVG(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'AvgExecutionTime' AND @SortMode = 'DESC' THEN (AVG(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MaxExecutionTime' AND @SortMode = 'ASC' THEN (MAX(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MaxExecutionTime' AND @SortMode = 'DESC' THEN (MAX(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MinExecutionTime' AND @SortMode = 'ASC' THEN (MIN(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MinExecutionTime' AND @SortMode = 'DESC' THEN (MIN(CONVERT(float, (endDate - StartDate)) * 1000*60*60*24) / 1000) END DESC
			) AS RowNum
		  FROM [ArubaMessageBroker].[dbo].[MessageQueue] WITH(NOLOCK)
			WHERE InsertDate >= DateAdd(minute, -(@MinuteDeltaTime), GetDate()) AND [IsProcessed] = 1
			GROUP BY WorkflowClassName;

	SELECT WorkflowClassName, CountRows, AvgQueueTime, MaxQueueTime, MinQueueTime, AvgExecutionTime, MaxExecutionTime, MinExecutionTime FROM @stats
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @stats;
END
GO

COMMIT
GO
