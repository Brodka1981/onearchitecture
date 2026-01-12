USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceInsertMatchCriteria')
    DROP PROCEDURE [dbo].[PassiveInvoiceInsertMatchCriteria]
GO

CREATE PROCEDURE [dbo].[PassiveInvoiceInsertMatchCriteria]
	@PassiveInvoiceProviderId INT, 
	@PassiveInvoiceEntryTypeId INT, 
	@Name VARCHAR(100),
	@Value VARCHAR(100),
	@CreatedByUser VARCHAR(50)
AS
BEGIN
	DECLARE @PassiveInvoiceMatchCriteriaId int;
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @CreatedOnUtc Datetime = GETUTCDATE();

    -- Insert statements for procedure here
	INSERT INTO PassiveInvoiceMatchCriterias([PassiveInvoiceProviderId],[PassiveInvoiceEntryTypeId],[Name],[Value],[CreatedOnUtc],[CreatedByUser])
	VALUES (@PassiveInvoiceProviderId, @PassiveInvoiceEntryTypeId, @Name, @Value, @CreatedOnUtc, @CreatedByUser)
	
	SET @PassiveInvoiceMatchCriteriaId = SCOPE_IDENTITY();

	SELECT @PassiveInvoiceMatchCriteriaId AS PassiveInvoiceMatchCriteriaId
END

GO