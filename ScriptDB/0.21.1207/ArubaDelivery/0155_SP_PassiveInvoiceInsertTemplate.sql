USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertTemplate')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertTemplate]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertTemplate]
	@PassiveInvoiceTypeId INT, 
	@Name VARCHAR(100),
	@Description VARCHAR(100),
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceTemplateID int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO PassiveInvoiceTemplates([PassiveInvoiceTypeId],[Name],[Description],[CreatedOnUtc],[CreatedByUser])
	VALUES (@PassiveInvoiceTypeId, @Name, @Description, @CreatedOnUtc, @CreatedByUser)
	
	SET @PassiveInvoiceTemplateID = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceTemplateID AS PassiveInvoiceTemplateID
END

GO