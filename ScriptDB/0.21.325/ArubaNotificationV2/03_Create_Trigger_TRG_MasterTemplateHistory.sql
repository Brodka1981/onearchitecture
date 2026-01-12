SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF OBJECT_ID ('[dbo].[TRG_MasterTemplateHistory]', 'TR') IS NOT NULL
    DROP TRIGGER [dbo].[TRG_MasterTemplateHistory];
GO

CREATE TRIGGER [dbo].[TRG_MasterTemplateHistory] 
	ON [dbo].[MasterTemplates]
AFTER INSERT, UPDATE
AS
	SET NOCOUNT ON
	INSERT INTO [dbo].[MasterTemplateHistory]
		([MasterTemplateID]
		,[MasterTemplateName]
		,[Description]
		,[StatusID]
		,[TemplateContent]
		,[Note]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy])
	SELECT
		 [MasterTemplateID]
		,[MasterTemplateName]
		,[Description]
		,[StatusID]
		,[TemplateContent]
		,[Note]
		,[CreatedOnUtc]
		,[CreatedBy]
		,[ModifiedOnUtc]
		,[ModifiedBy]
	FROM inserted
GO

COMMIT
GO
