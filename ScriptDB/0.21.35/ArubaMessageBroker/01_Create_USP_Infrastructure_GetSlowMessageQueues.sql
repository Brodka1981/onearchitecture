USE [ArubaMessageBroker]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetSlowMessageQueues')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetSlowMessageQueues]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetSlowMessageQueues]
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

	DECLARE @TempMessages TABLE (
		 [RowNum] INT PRIMARY KEY
		,[MessageID] INT NOT NULL
		,[WorkflowClassAssembly] VARCHAR(250) NOT NULL
		,[WorkflowClassName] VARCHAR(250) NOT NULL
		,[IsAsync] BIT NOT NULL
		,[IsProcessed] BIT NOT NULL
		,[IsSuccess] BIT NULL
		,[IsRunning] BIT NOT NULL
		,[IsToRetry] BIT NULL
		,[NextAttempDelaySec] INT NULL
		,[CurrentStep] INT NULL
		,[TotalSteps] INT NULL
		,[CurrentAttemp] INT NULL
		,[MaxAttemps] INT NULL
		,[IsReversing] BIT NOT NULL
		,[HasError] BIT NULL
		,[HasReverseError] BIT NULL
		,[IsReversed] BIT NULL
		,[InsertDate] DATETIME NOT NULL
		,[UpdateDate] DATETIME NULL
		,[StartDate] DATETIME NULL
		,[EndDate] DATETIME NULL
		,[AppName] VARCHAR(50) NULL
		,[RequestID] VARCHAR(50) NULL
	)

	INSERT INTO @TempMessages ([MessageID],[WorkflowClassAssembly],[WorkflowClassName],[IsAsync],[IsProcessed],[IsSuccess],[IsRunning]
		,[IsToRetry],[NextAttempDelaySec],[CurrentStep],[TotalSteps],[CurrentAttemp],[MaxAttemps],[IsReversing],[HasError],[HasReverseError]
		,[IsReversed],[InsertDate],[UpdateDate],[StartDate],[EndDate],[AppName],[RequestID],[RowNum])
		SELECT
			 q.[MessageID]
			,q.[WorkflowClassAssembly]
			,q.[WorkflowClassName]
			--,q.[WorkflowParameters]
			,q.[IsAsync]
			,q.[IsProcessed]
			,q.[IsSuccess]
			,q.[IsRunning]
			,q.[IsToRetry]
			,q.[NextAttempDelaySec]
			,q.[CurrentStep]
			,q.[TotalSteps]
			,q.[CurrentAttemp]
			,q.[MaxAttemps]
			--,q.[CanReverse]
			--,q.[CanRetry]
			,q.[IsReversing]
			,q.[HasError]
			--,q.[Error]
			,q.[HasReverseError]
			--,q.[ReverseError]
			,q.[IsReversed]
			,q.[InsertDate]
			,q.[UpdateDate]
			,q.[StartDate]
			,q.[EndDate]
			--,q.[ClientIP]
			,q.[AppName]
			--,q.[Login]
			--,q.[CompanyID]
			--,q.[SessionID]
			,q.[RequestID]
			--,q.[ReferenceID]
			--,q.[ReferenceValue]
			--,q.[Controller]
			--,q.[Action]
			--,q.[Version]
			--,q.[QueueConfigName]
			--,q.[Result]
			--,q.[MessageBrokerRequest]
			--,q.[ParentMessageID]
			--,q.[SysError]
			--,q.[InitialMsgProvider]
			--,q.[MsgProvider]
			--,q.[ServerIP]
			--,q.[ConsoleID]
			--,q.[CallerIP]
			,ROW_NUMBER() OVER (ORDER BY
				CASE WHEN @SortBy = 'MessageID'					AND @SortMode = 'ASC' THEN q.[MessageID]              END ASC,
				CASE WHEN @SortBy = 'WorkflowClassAssembly'     AND @SortMode = 'ASC' THEN q.[WorkflowClassAssembly]  END ASC,
				CASE WHEN @SortBy = 'WorkflowClassName'         AND @SortMode = 'ASC' THEN q.[WorkflowClassName]      END ASC,
				CASE WHEN @SortBy = 'IsAsync'                   AND @SortMode = 'ASC' THEN q.[IsAsync]                END ASC,
				CASE WHEN @SortBy = 'IsProcessed'               AND @SortMode = 'ASC' THEN q.[IsProcessed]            END ASC,
				CASE WHEN @SortBy = 'IsSuccess'                 AND @SortMode = 'ASC' THEN q.[IsSuccess]              END ASC,
				CASE WHEN @SortBy = 'IsRunning'                 AND @SortMode = 'ASC' THEN q.[IsRunning]              END ASC,
				CASE WHEN @SortBy = 'IsToRetry'                 AND @SortMode = 'ASC' THEN q.[IsToRetry]              END ASC,
				CASE WHEN @SortBy = 'NextAttempDelaySec'        AND @SortMode = 'ASC' THEN q.[NextAttempDelaySec]     END ASC,
				CASE WHEN @SortBy = 'CurrentStep'               AND @SortMode = 'ASC' THEN q.[CurrentStep]            END ASC,
				CASE WHEN @SortBy = 'TotalSteps'                AND @SortMode = 'ASC' THEN q.[TotalSteps]             END ASC,
				CASE WHEN @SortBy = 'CurrentAttemp'             AND @SortMode = 'ASC' THEN q.[CurrentAttemp]          END ASC,
				CASE WHEN @SortBy = 'MaxAttemps'                AND @SortMode = 'ASC' THEN q.[MaxAttemps]             END ASC,
				CASE WHEN @SortBy = 'IsReversing'               AND @SortMode = 'ASC' THEN q.[IsReversing]            END ASC,
				CASE WHEN @SortBy = 'HasError'                  AND @SortMode = 'ASC' THEN q.[HasError]               END ASC,
				CASE WHEN @SortBy = 'HasReverseError'           AND @SortMode = 'ASC' THEN q.[HasReverseError]        END ASC,
				CASE WHEN @SortBy = 'IsReversed'                AND @SortMode = 'ASC' THEN q.[IsReversed]             END ASC,
				CASE WHEN @SortBy = 'InsertDate'                AND @SortMode = 'ASC' THEN q.[InsertDate]             END ASC,
				CASE WHEN @SortBy = 'UpdateDate'                AND @SortMode = 'ASC' THEN q.[UpdateDate]             END ASC,
				CASE WHEN @SortBy = 'StartDate'                 AND @SortMode = 'ASC' THEN q.[StartDate]              END ASC,
				CASE WHEN @SortBy = 'EndDate'                   AND @SortMode = 'ASC' THEN q.[EndDate]                END ASC,
				CASE WHEN @SortBy = 'AppName'                   AND @SortMode = 'ASC' THEN q.[AppName]                END ASC,
				CASE WHEN @SortBy = 'RequestID'                 AND @SortMode = 'ASC' THEN q.[RequestID]              END ASC,
			
				CASE WHEN @SortBy = 'MessageID'					AND @SortMode = 'DESC' THEN q.[MessageID]              END DESC,
				CASE WHEN @SortBy = 'WorkflowClassAssembly'     AND @SortMode = 'DESC' THEN q.[WorkflowClassAssembly]  END DESC,
				CASE WHEN @SortBy = 'WorkflowClassName'         AND @SortMode = 'DESC' THEN q.[WorkflowClassName]      END DESC,
				CASE WHEN @SortBy = 'IsAsync'                   AND @SortMode = 'DESC' THEN q.[IsAsync]                END DESC,
				CASE WHEN @SortBy = 'IsProcessed'               AND @SortMode = 'DESC' THEN q.[IsProcessed]            END DESC,
				CASE WHEN @SortBy = 'IsSuccess'                 AND @SortMode = 'DESC' THEN q.[IsSuccess]              END DESC,
				CASE WHEN @SortBy = 'IsRunning'                 AND @SortMode = 'DESC' THEN q.[IsRunning]              END DESC,
				CASE WHEN @SortBy = 'IsToRetry'                 AND @SortMode = 'DESC' THEN q.[IsToRetry]              END DESC,
				CASE WHEN @SortBy = 'NextAttempDelaySec'        AND @SortMode = 'DESC' THEN q.[NextAttempDelaySec]     END DESC,
				CASE WHEN @SortBy = 'CurrentStep'               AND @SortMode = 'DESC' THEN q.[CurrentStep]            END DESC,
				CASE WHEN @SortBy = 'TotalSteps'                AND @SortMode = 'DESC' THEN q.[TotalSteps]             END DESC,
				CASE WHEN @SortBy = 'CurrentAttemp'             AND @SortMode = 'DESC' THEN q.[CurrentAttemp]          END DESC,
				CASE WHEN @SortBy = 'MaxAttemps'                AND @SortMode = 'DESC' THEN q.[MaxAttemps]             END DESC,
				CASE WHEN @SortBy = 'IsReversing'               AND @SortMode = 'DESC' THEN q.[IsReversing]            END DESC,
				CASE WHEN @SortBy = 'HasError'                  AND @SortMode = 'DESC' THEN q.[HasError]               END DESC,
				CASE WHEN @SortBy = 'HasReverseError'           AND @SortMode = 'DESC' THEN q.[HasReverseError]        END DESC,
				CASE WHEN @SortBy = 'IsReversed'                AND @SortMode = 'DESC' THEN q.[IsReversed]             END DESC,
				CASE WHEN @SortBy = 'InsertDate'                AND @SortMode = 'DESC' THEN q.[InsertDate]             END DESC,
				CASE WHEN @SortBy = 'UpdateDate'                AND @SortMode = 'DESC' THEN q.[UpdateDate]             END DESC,
				CASE WHEN @SortBy = 'StartDate'                 AND @SortMode = 'DESC' THEN q.[StartDate]              END DESC,
				CASE WHEN @SortBy = 'EndDate'                   AND @SortMode = 'DESC' THEN q.[EndDate]                END DESC,
				CASE WHEN @SortBy = 'AppName'                   AND @SortMode = 'DESC' THEN q.[AppName]                END DESC,
				CASE WHEN @SortBy = 'RequestID'                 AND @SortMode = 'DESC' THEN q.[RequestID]              END DESC
			) AS RowNum
		FROM [MessageQueue] q WITH(NOLOCK)
		WHERE
			q.EndDate >= DATEADD(HOUR, - @Hours, @NOW)
			AND 
			(
				(q.IsSuccess = 1 AND (
					(q.IsAsync = 0 AND DATEDIFF(SECOND, q.StartDate, q.EndDate) >= @MaxSec)
					OR (q.IsAsync = 1 AND DATEDIFF(SECOND, q.StartDate, q.EndDate) >= @MaxAsyncSec))
				)
				OR
				(q.IsRunning = 1 AND (
					(q.IsAsync = 0 AND DATEDIFF(SECOND, q.StartDate, @NOW) >= @MaxSec)
					OR (q.IsAsync = 1 AND DATEDIFF(SECOND, q.StartDate, @NOW) >= @MaxAsyncSec))
				)
			);

	SELECT
		[MessageID],[WorkflowClassAssembly],[WorkflowClassName],[IsAsync],[IsProcessed],[IsSuccess],[IsRunning]
		,[IsToRetry],[NextAttempDelaySec],[CurrentStep],[TotalSteps],[CurrentAttemp],[MaxAttemps],[IsReversing],[HasError],[HasReverseError]
		,[IsReversed],[InsertDate],[UpdateDate],[StartDate],[EndDate],[AppName],[RequestID]
	FROM @TempMessages
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	SELECT @TotRec = COUNT(*) FROM @TempMessages;

END
GO

COMMIT TRAN