SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetConfigQueues')
	DROP PROCEDURE dbo.[USP_Infrastructure_GetConfigQueues]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetConfigQueues]
	@Name varchar(50),
	@IsEnabled bit,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
AS
BEGIN
	SELECT @TotRec = COUNT(*)	FROM ConfigQueue cq
		WHERE (@Name IS NULL OR cq.[Name] LIKE '%' + @Name + '%')
		AND (@IsEnabled IS NULL OR cq.IsEnabled = @IsEnabled);

	SELECT A.* FROM (
	  SELECT cq.[Name], cq.[IsEnabled], cq.[IsDefault], cq.[ConsumerInstances], cq.[ExchangeName], cq.[QueueName], cq.[ExchangeNameDL], cq.[QueueNameDL], cq.[DeadLetterQueueTTLSec], 
	  ROW_NUMBER() OVER ( ORDER BY
		CASE WHEN @SortBy = 'Name' AND @SortMode = 'ASC' THEN [Name] END ASC,
		CASE WHEN @SortBy = 'Name' AND @SortMode = 'DESC' THEN [Name] END DESC,
		CASE WHEN @SortBy = 'IsEnabled' AND @SortMode = 'ASC' THEN [IsEnabled] END ASC,
		CASE WHEN @SortBy = 'IsEnabled' AND @SortMode = 'DESC' THEN [IsEnabled] END DESC,
		CASE WHEN @SortBy = 'IsDefault' AND @SortMode = 'ASC' THEN [IsDefault] END ASC,
		CASE WHEN @SortBy = 'IsDefault' AND @SortMode = 'DESC' THEN [IsDefault] END DESC,
		CASE WHEN @SortBy = 'ConsumerInstances' AND @SortMode = 'ASC' THEN [ConsumerInstances] END ASC,
		CASE WHEN @SortBy = 'ConsumerInstances' AND @SortMode = 'DESC' THEN [ConsumerInstances] END DESC,
		CASE WHEN @SortBy = 'ExchangeName' AND @SortMode = 'ASC' THEN [ExchangeName] END ASC,
		CASE WHEN @SortBy = 'ExchangeName' AND @SortMode = 'DESC' THEN [ExchangeName] END DESC,
		CASE WHEN @SortBy = 'QueueName' AND @SortMode = 'ASC' THEN [QueueName] END ASC,
		CASE WHEN @SortBy = 'QueueName' AND @SortMode = 'DESC' THEN [QueueName] END DESC,
		CASE WHEN @SortBy = 'ExchangeNameDL' AND @SortMode = 'ASC' THEN [ExchangeNameDL] END ASC,
		CASE WHEN @SortBy = 'ExchangeNameDL' AND @SortMode = 'DESC' THEN [ExchangeNameDL] END DESC,
		CASE WHEN @SortBy = 'QueueNameDL' AND @SortMode = 'ASC' THEN [QueueNameDL] END ASC,
		CASE WHEN @SortBy = 'QueueNameDL' AND @SortMode = 'DESC' THEN [QueueNameDL] END DESC,
		CASE WHEN @SortBy = 'DeadLetterQueueTTLSec' AND @SortMode = 'ASC' THEN [DeadLetterQueueTTLSec] END ASC,
		CASE WHEN @SortBy = 'DeadLetterQueueTTLSec' AND @SortMode = 'DESC' THEN [DeadLetterQueueTTLSec] END DESC
		) AS RowNum
	  FROM [ArubaMessageBroker].[dbo].[ConfigQueue] cq
		WHERE (@Name IS NULL OR cq.[Name] LIKE '%' + @Name + '%')
		AND (@IsEnabled IS NULL OR cq.IsEnabled = @IsEnabled)
	  ) AS A
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO
