SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplateVersions')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateVersions]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplateVersions]
	@MasterTemplateID INT,
	@CurrentPage INT,
	@PageSize INT,	
	@TotRec INT = NULL OUTPUT
AS
BEGIN
	
	DECLARE @temp TABLE (
			[RowNum] INT PRIMARY KEY,
			[MasterTemplateHistoryID] [INT] NOT NULL,
			[MasterTemplateID] [INT] NOT NULL,
			[MasterTemplateName] [VARCHAR](50) NOT NULL,
			[Description] [NVARCHAR](255) NOT NULL,
			[StatusID] [INT] NOT NULL,
			[Note] [NVARCHAR](255) NULL,
			[CreatedOnUtc] [DATETIME] NOT NULL,
			[CreatedBy] [NVARCHAR](50) NOT NULL,
			[ModifiedOnUtc] [DATETIME] NULL,
			[ModifiedBy] [NVARCHAR](50) NULL
		);


INSERT INTO    @temp (
			   [MasterTemplateHistoryID]
		    ,  [MasterTemplateID]
			,  [MasterTemplateName]
			,  [Description]
		    ,  [StatusID]
			,  [Note]
		    ,  [CreatedOnUtc]
		    ,  [CreatedBy]
		    ,  [ModifiedOnUtc]
		    ,  [ModifiedBy]
			,  [RowNum]
			)
	  SELECT m.[MasterTemplateHistoryID]
			,m.[MasterTemplateID]
			,m.[MasterTemplateName]
			,m.[Description]
			,m.[StatusID]
			,m.[Note]
			,m.[CreatedOnUtc]
			,m.[CreatedBy]
			,m.[ModifiedOnUtc]
			,m.[ModifiedBy]
			,  ROW_NUMBER() OVER (ORDER BY m.[MasterTemplateHistoryID] DESC) AS [RowNum]
		FROM   [MasterTemplateHistory] m
	   WHERE m.[MasterTemplateID] = @MasterTemplateID

	 SELECT  [MasterTemplateHistoryID]
			,[MasterTemplateID]
			,[MasterTemplateName]
			,[Description]
			,[StatusID]
			,[Note]
			,[CreatedOnUtc]
			,[CreatedBy]
			,[ModifiedOnUtc]
			,[ModifiedBy]
	   FROM  @temp
	  WHERE (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
	    AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)));

	 SELECT  @TotRec = COUNT(*) FROM @temp;

END
GO

COMMIT TRAN
GO
