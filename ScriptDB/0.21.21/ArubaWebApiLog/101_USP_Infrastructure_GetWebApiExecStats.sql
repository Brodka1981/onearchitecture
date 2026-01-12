SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaWebApiLog]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetWebApiExecStats')
	DROP PROCEDURE dbo.[USP_Infrastructure_GetWebApiExecStats]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetWebApiExecStats]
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
		Request_Controller varchar(255),
		Request_Action varchar(255),
		CountRows int NULL,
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
	
	INSERT INTO @stats (Request_Controller, Request_Action, CountRows, AvgExecutionTime, MaxExecutionTime, MinExecutionTime, RowNum)
		SELECT Request_Controller AS Request_Controller, Request_Action AS Request_Action, 
			COUNT(*) AS CountRows,
			(AVG(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) AS AvgExecutionTime, 
			(MAX(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) AS MaxExecutionTime, 
			(MIN(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) AS MinExecutionTime, 
		  ROW_NUMBER() OVER ( ORDER BY
			CASE WHEN @SortBy = 'Request_Controller' AND @SortMode = 'ASC' THEN [Request_Controller] END ASC,
			CASE WHEN @SortBy = 'Request_Controller' AND @SortMode = 'DESC' THEN [Request_Controller] END DESC,
			CASE WHEN @SortBy = 'Request_Action' AND @SortMode = 'ASC' THEN [Request_Action] END ASC,
			CASE WHEN @SortBy = 'Request_Action' AND @SortMode = 'DESC' THEN [Request_Action] END DESC,
			CASE WHEN @SortBy = 'CountRows' AND @SortMode = 'ASC' THEN COUNT(*) END ASC,
			CASE WHEN @SortBy = 'CountRows' AND @SortMode = 'DESC' THEN COUNT(*) END DESC,
			CASE WHEN @SortBy = 'AvgExecutionTime' AND @SortMode = 'ASC' THEN (AVG(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'AvgExecutionTime' AND @SortMode = 'DESC' THEN (AVG(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MaxExecutionTime' AND @SortMode = 'ASC' THEN (MAX(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MaxExecutionTime' AND @SortMode = 'DESC' THEN (MAX(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END DESC,
			CASE WHEN @SortBy = 'MinExecutionTime' AND @SortMode = 'ASC' THEN (MIN(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END ASC,
			CASE WHEN @SortBy = 'MinExecutionTime' AND @SortMode = 'DESC' THEN (MIN(CONVERT(float, (Response_Date - Request_Date)) * 1000*60*60*24) / 1000) END DESC
			) AS RowNum
		  FROM [dbo].[WebApiLog] WITH(NOLOCK)
			WHERE 
				LogDate >= DateAdd(minute, -(@MinuteDeltaTime), GetDate()) 
				AND LogType = 'RESPONSE'
			GROUP BY Request_Controller, Request_Action;

	SELECT Request_Controller, Request_Action, CountRows, AvgExecutionTime, MaxExecutionTime, MinExecutionTime FROM @stats
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @stats;
END
GO

COMMIT
GO
