USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceCreateInvoiceItem')
    DROP PROCEDURE [dbo].[PassiveInvoiceCreateInvoiceItem]
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'PassiveInvoiceCreateInvoiceItemDetail')
    DROP PROCEDURE [dbo].[PassiveInvoiceCreateInvoiceItemDetail]
GO
		
CREATE PROCEDURE [dbo].[PassiveInvoiceCreateInvoiceItem]
	@PassiveInvoiceId INT
   ,@Code VARCHAR(100)
   ,@Description VARCHAR(300)
   ,@ResourceId VARCHAR(100)
   ,@PeriodStart DATETIME
   ,@PeriodEnd DATETIME
   ,@Quantity INT
   ,@UnitPrice DECIMAL(18, 2)
   ,@TotalPrice DECIMAL(18, 2)
   ,@CustomDataXml NVARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

    DECLARE @PassiveInvoiceItemId INT;

   	INSERT INTO PassiveInvoiceItems
           ([PassiveInvoiceId]
		   ,[ReconciliationStatusId], [ReconciliationErrorCode], [ReconciliationErrorDescription]
           ,[PassiveInvoiceTemplateEntryId], [Code], [Description], [ResourceId]
           ,[PeriodStart], [PeriodEnd]
           ,[Quantity], [UnitPrice], [TotalPrice])
     VALUES
           (@PassiveInvoiceId
		   ,1, NULL, NULL
           ,NULL, @Code, @Description, @ResourceId 
           ,@PeriodStart, @PeriodEnd 
           ,@Quantity, @UnitPrice, @TotalPrice)

	SET @PassiveInvoiceItemId = SCOPE_IDENTITY();

	DECLARE @xmlHandle INT;
	EXEC sp_xml_preparedocument @xmlHandle OUTPUT, @CustomDataXml;

	INSERT INTO PassiveInvoiceItemDetails (PassiveInvoiceItemId, ColumnName, [Value])
		SELECT @PassiveInvoiceItemId, [Key], [Value]
			FROM OPENXML(@xmlHandle, '/ROOT/Data') WITH ([Key] varchar(100) '@Key', [Value] varchar(300) '@Value');

	EXEC sp_xml_removedocument @xmlHandle;
	
	SELECT @PassiveInvoiceItemId AS PassiveInvoiceItemId
	
END

GO
