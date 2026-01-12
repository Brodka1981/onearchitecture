SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaMessageBroker]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetSchedulers')
	DROP PROCEDURE dbo.[USP_Infrastructure_GetSchedulers]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_GetSchedulers]
	@SchedulerID int,
	@Name varchar(50),
	@Enabled bit,

	@SortBy nvarchar(50),
	@SortMode nvarchar(50),
	@CurrentPage int,
	@PageSize int,	
	@TotRec int = NULL OUTPUT
AS
BEGIN
	SELECT @TotRec = COUNT(*) FROM Scheduler s
		WHERE (@SchedulerID IS NULL OR s.[SchedulerID] = @SchedulerID)
		AND (@Name IS NULL OR s.[Name] LIKE '%' + @Name + '%')
		AND (@Enabled IS NULL OR s.[Enabled] = @Enabled);

	SELECT A.* FROM (
	  SELECT s.SchedulerID, s.Name, s.ConsoleID, s.CompanyID, s.BrandID, s.[Login], s.WorkflowClassAssembly, s.WorkflowClassName, s.MessageBrokerRequest, s.[Enabled], s.InitialDate, s.NextDate, s.ExpiryDate, s.LastExecutionDate, s.UM, s.NextQuantity, s.IsRunning, s.CurrentSchedulerExecutionsID, s.DeltaTryExecutionQuantity, s.DeltaTryExecutionUM, s.UpdateDate,
	  ROW_NUMBER() OVER ( ORDER BY
		CASE WHEN @SortBy = 'SchedulerID' AND @SortMode = 'ASC' THEN [SchedulerID] END ASC,
		CASE WHEN @SortBy = 'SchedulerID' AND @SortMode = 'DESC' THEN [SchedulerID] END DESC,
		CASE WHEN @SortBy = 'Name' AND @SortMode = 'ASC' THEN [Name] END ASC,
		CASE WHEN @SortBy = 'Name' AND @SortMode = 'DESC' THEN [Name] END DESC,
		CASE WHEN @SortBy = 'ConsoleID' AND @SortMode = 'ASC' THEN [ConsoleID] END ASC,
		CASE WHEN @SortBy = 'ConsoleID' AND @SortMode = 'DESC' THEN [ConsoleID] END DESC,
		CASE WHEN @SortBy = 'CompanyID' AND @SortMode = 'ASC' THEN [CompanyID] END ASC,
		CASE WHEN @SortBy = 'CompanyID' AND @SortMode = 'DESC' THEN [CompanyID] END DESC,
		CASE WHEN @SortBy = 'BrandID' AND @SortMode = 'ASC' THEN [BrandID] END ASC,
		CASE WHEN @SortBy = 'BrandID' AND @SortMode = 'DESC' THEN [BrandID] END DESC,
		CASE WHEN @SortBy = 'Login' AND @SortMode = 'ASC' THEN [Login] END ASC,
		CASE WHEN @SortBy = 'Login' AND @SortMode = 'DESC' THEN [Login] END DESC,
		CASE WHEN @SortBy = 'WorkflowClassAssembly' AND @SortMode = 'ASC' THEN [WorkflowClassAssembly] END ASC,
		CASE WHEN @SortBy = 'WorkflowClassAssembly' AND @SortMode = 'DESC' THEN [WorkflowClassAssembly] END DESC,
		CASE WHEN @SortBy = 'WorkflowClassName' AND @SortMode = 'ASC' THEN [WorkflowClassName] END ASC,
		CASE WHEN @SortBy = 'WorkflowClassName' AND @SortMode = 'DESC' THEN [WorkflowClassName] END DESC,
		CASE WHEN @SortBy = 'MessageBrokerRequest' AND @SortMode = 'ASC' THEN [MessageBrokerRequest] END ASC,
		CASE WHEN @SortBy = 'MessageBrokerRequest' AND @SortMode = 'DESC' THEN [MessageBrokerRequest] END DESC,
		CASE WHEN @SortBy = 'Enabled' AND @SortMode = 'ASC' THEN [Enabled] END ASC,
		CASE WHEN @SortBy = 'Enabled' AND @SortMode = 'DESC' THEN [Enabled] END DESC,
		CASE WHEN @SortBy = 'InitialDate' AND @SortMode = 'ASC' THEN [InitialDate] END ASC,
		CASE WHEN @SortBy = 'InitialDate' AND @SortMode = 'DESC' THEN [InitialDate] END DESC,
		CASE WHEN @SortBy = 'NextDate' AND @SortMode = 'ASC' THEN [NextDate] END ASC,
		CASE WHEN @SortBy = 'NextDate' AND @SortMode = 'DESC' THEN [NextDate] END DESC,
		CASE WHEN @SortBy = 'ExpiryDate' AND @SortMode = 'ASC' THEN [ExpiryDate] END ASC,
		CASE WHEN @SortBy = 'ExpiryDate' AND @SortMode = 'DESC' THEN [ExpiryDate] END DESC,
		CASE WHEN @SortBy = 'LastExecutionDate' AND @SortMode = 'ASC' THEN [LastExecutionDate] END ASC,
		CASE WHEN @SortBy = 'LastExecutionDate' AND @SortMode = 'DESC' THEN [LastExecutionDate] END DESC,
		CASE WHEN @SortBy = 'UM' AND @SortMode = 'ASC' THEN [UM] END ASC,
		CASE WHEN @SortBy = 'UM' AND @SortMode = 'DESC' THEN [UM] END DESC,
		CASE WHEN @SortBy = 'NextQuantity' AND @SortMode = 'ASC' THEN [NextQuantity] END ASC,
		CASE WHEN @SortBy = 'NextQuantity' AND @SortMode = 'DESC' THEN [NextQuantity] END DESC,
		CASE WHEN @SortBy = 'IsRunning' AND @SortMode = 'ASC' THEN [IsRunning] END ASC,
		CASE WHEN @SortBy = 'IsRunning' AND @SortMode = 'DESC' THEN [IsRunning] END DESC,
		CASE WHEN @SortBy = 'CurrentSchedulerExecutionsID' AND @SortMode = 'ASC' THEN [CurrentSchedulerExecutionsID] END ASC,
		CASE WHEN @SortBy = 'CurrentSchedulerExecutionsID' AND @SortMode = 'DESC' THEN [CurrentSchedulerExecutionsID] END DESC,
		CASE WHEN @SortBy = 'DeltaTryExecutionQuantity' AND @SortMode = 'ASC' THEN [DeltaTryExecutionQuantity] END ASC,
		CASE WHEN @SortBy = 'DeltaTryExecutionQuantity' AND @SortMode = 'DESC' THEN [DeltaTryExecutionQuantity] END DESC,
		CASE WHEN @SortBy = 'DeltaTryExecutionUM' AND @SortMode = 'ASC' THEN [DeltaTryExecutionUM] END ASC,
		CASE WHEN @SortBy = 'DeltaTryExecutionUM' AND @SortMode = 'DESC' THEN [DeltaTryExecutionUM] END DESC,
		CASE WHEN @SortBy = 'UpdateDate' AND @SortMode = 'ASC' THEN [UpdateDate] END ASC,
		CASE WHEN @SortBy = 'UpdateDate' AND @SortMode = 'DESC' THEN [UpdateDate] END DESC
		) AS RowNum
	  FROM [ArubaMessageBroker].[dbo].[Scheduler] s
		WHERE (@SchedulerID IS NULL OR s.[SchedulerID] = @SchedulerID)
		AND (@Name IS NULL OR s.[Name] LIKE '%' + @Name + '%')
		AND (@Enabled IS NULL OR s.[Enabled] = @Enabled)
	  ) AS A
	 WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
		AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
END
GO

COMMIT
GO
