USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[PassiveInvoiceInsertTemplateEntry]
	@TemplateId INT, 
	@EntryId INT,
	@Priority INT,
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc DATETIME = GETUTCDATE();

	INSERT INTO PassiveInvoiceTemplateEntries
		(PassiveInvoiceTemplateId, PassiveInvoiceEntryId, Priority, CreatedOnUtc, CreatedByUser)
		VALUES (@TemplateId, @EntryId, @Priority, @CreatedOnUtc, @CreatedByUser)
	
	DECLARE @PassiveInvoiceTemplateEntryId INT;
	SET @PassiveInvoiceTemplateEntryId = SCOPE_IDENTITY();
	SELECT @PassiveInvoiceTemplateEntryId AS PassiveInvoiceTemplateEntryId
END
GO
