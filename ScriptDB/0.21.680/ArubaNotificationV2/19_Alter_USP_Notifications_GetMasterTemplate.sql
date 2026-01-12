SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetMasterTemplate')
	DROP PROCEDURE [dbo].[USP_Notifications_GetMasterTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetMasterTemplate]
	@MasterTemplateID INT = NULL,
	@MasterTemplateName VARCHAR(50) = NULL
AS
BEGIN
	
	IF(@MasterTemplateID IS NOT NULL)
	BEGIN
		IF NOT EXISTS(SELECT TOP 1 1 FROM [MasterTemplates] WHERE [MasterTemplateID] = @MasterTemplateID)
		BEGIN
			RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
			RETURN;
		END
	END
	ELSE
	BEGIN
		SELECT @MasterTemplateID = [MasterTemplateID] 
		  FROM [MasterTemplates]
		 WHERE [MasterTemplateName] = @MasterTemplateName
	END

	IF (@MasterTemplateID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_MASTER_TEMPLATE|Master Template does not exist.', 16, 1);
		RETURN;
	END

	
	  SELECT m.[MasterTemplateID]
		    ,m.[MasterTemplateName]
		    ,m.[Description]
		    ,m.[StatusID]
		    ,m.[TemplateContent]
		    ,m.[Note]
		    ,m.[CreatedOnUtc]
		    ,m.[CreatedBy]
		    ,m.[ModifiedOnUtc]
		    ,m.[ModifiedBy]
		    ,  CAST(
				ISNULL(
					(SELECT TOP 1 1 FROM     [MasterTemplateUsedResources] mur
				    		   LEFT JOIN     [Resources] r 
				    				  ON   r.[ResourceName] = mur.[ResourceName]
				    			   WHERE mur.[MasterTemplateID] = m.[MasterTemplateID]
				    				 AND   r.[ResourceID] IS NULL)
				, 0) 
				As BIT) As [WrongResources]
			,  CAST(
				ISNULL(
					(SELECT TOP 1 1 FROM     [MasterTemplateUsedSnippets] mus
				    		   LEFT JOIN     [Snippets] s 
				    				  ON   s.[SnippetName] = mus.[SnippetName]
				    			   WHERE mus.[MasterTemplateID] = m.[MasterTemplateID]
				    				 AND ( s.[SnippetID] IS NULL
									  OR   s.[Parameters] != mus.[Parameters])
					)
				, 0) 
				As BIT) As [WrongSnippets]
			,  [dbo].[FN_Notifications_GetMasterTemplateActiveReleasesXML](m.[MasterTemplateID]) As [ActiveReleases]
	    FROM   [MasterTemplates] m
	   WHERE m.[MasterTemplateID] = @MasterTemplateID

END
GO

COMMIT TRAN
GO
