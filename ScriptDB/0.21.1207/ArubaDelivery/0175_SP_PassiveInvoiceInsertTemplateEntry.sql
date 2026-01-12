USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplateEntry')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntry]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntry]
	@TemplateId INT, 
	@EntryId INT,
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceTemplateEntryId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO PassiveInvoiceTemplateEntries([PassiveInvoiceTemplateId],[PassiveInvoiceEntryId],[CreatedOnUtc],[CreatedByUser])
	VALUES (@TemplateId, @EntryId, @CreatedOnUtc, @CreatedByUser)
	
	SET @PassiveInvoiceTemplateEntryId = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceTemplateEntryId AS PassiveInvoiceTemplateEntryId
END

GO