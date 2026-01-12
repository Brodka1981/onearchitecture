USE ArubaDelivery 
GO

SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'FiberServiceCostSummaryReportInvoiceFileTemplateId') IS NULL
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        ADD FiberServiceCostSummaryReportInvoiceFileTemplateId INT NULL;
END;

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'SortOrder') IS NULL
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        ADD SortOrder INT NULL;
END;

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'ExcelSheetName') IS NULL
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        ADD ExcelSheetName NVARCHAR(128) NULL;
END;

IF EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_FiberServiceCostSummaryReportInvoiceFileTypes_FiberServiceProviders'
)
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
    DROP CONSTRAINT FK_FiberServiceCostSummaryReportInvoiceFileTypes_FiberServiceProviders;
END

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'FiberServiceProviderId') IS NOT NULL
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        DROP COLUMN FiberServiceProviderId
END;

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'HeaderDescriptor') IS NOT NULL
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        DROP COLUMN HeaderDescriptor;
END;
GO

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'ExcelSheetName') IS NOT NULL
BEGIN
    UPDATE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
    SET ExcelSheetName = CASE FiberServiceCostSummaryReportInvoiceFileTypeId
        WHEN 1  THEN 'PreProv_KIT'
        WHEN 2  THEN 'IAV in Attivazione'
        WHEN 3  THEN 'CD_IAV in Attivazione'
        WHEN 4  THEN 'BI1G_IAV in Attivazione'
        WHEN 5  THEN 'Servizi Agg'
        WHEN 6  THEN 'CD_Servizi Agg'
        WHEN 7  THEN 'Vendita'
        WHEN 8  THEN 'CD_Vendita'
        WHEN 9  THEN 'BI1G-Vendita'
        WHEN 10 THEN 'CPE'
        WHEN 11 THEN 'CD_CPE'
        WHEN 12 THEN 'BI1G_CPE'
        WHEN 13 THEN 'FTTH'
        WHEN 14 THEN 'CD_FTTH'
        WHEN 15 THEN 'BI1G_FTTH'
        WHEN 16 THEN 'Assurance'
        WHEN 17 THEN 'CD_Assurance'
        WHEN 18 THEN 'BI1G_Assurance'
        WHEN 19 THEN 'Assurance_ServAgg'
        WHEN 20 THEN 'Fastweb'
        ELSE ExcelSheetName
    END
    WHERE FiberServiceCostSummaryReportInvoiceFileTypeId IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20);
END;

IF COL_LENGTH('dbo.FiberServiceCostSummaryReportInvoiceFileTypes', 'SortOrder') IS NOT NULL
BEGIN
    UPDATE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
    SET SortOrder = CASE FiberServiceCostSummaryReportInvoiceFileTypeId
        WHEN 1  THEN 10
        WHEN 2  THEN 20
        WHEN 3  THEN 30
        WHEN 4  THEN 40
        WHEN 5  THEN 50
        WHEN 6  THEN 60
        WHEN 7  THEN 70
        WHEN 8  THEN 80
        WHEN 9  THEN 90
        WHEN 10 THEN 100
        WHEN 11 THEN 110
        WHEN 12 THEN 120
        WHEN 13 THEN 130
        WHEN 14 THEN 140
        WHEN 15 THEN 150
        WHEN 16 THEN 160
        WHEN 17 THEN 170
        WHEN 18 THEN 180
        WHEN 19 THEN 190
        WHEN 20 THEN 200
        ELSE ExcelSheetName
    END
    WHERE FiberServiceCostSummaryReportInvoiceFileTypeId IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20);
END;

UPDATE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
SET FiberServiceCostSummaryReportInvoiceFileTemplateId =
    CASE
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (1) THEN 1
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (2, 3, 4) THEN 2
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (5, 6) THEN 5
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (7, 8, 9) THEN 7
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (10, 11, 12) THEN 10
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (13, 14, 15) THEN 13
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (16, 17, 18, 19) THEN 16
        WHEN FiberServiceCostSummaryReportInvoiceFileTypeId IN (20) THEN 20
        ELSE FiberServiceCostSummaryReportInvoiceFileTemplateId
    END
WHERE FiberServiceCostSummaryReportInvoiceFileTypeId BETWEEN 1 AND 20;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.FiberServiceCostSummaryReportInvoiceFileTypes')
      AND name = 'IX_FiberServiceCostSummaryReportInvoiceFileTypes_ExcelSheetName'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberServiceCostSummaryReportInvoiceFileTypes_ExcelSheetName
        ON dbo.FiberServiceCostSummaryReportInvoiceFileTypes (ExcelSheetName)
        WHERE ExcelSheetName IS NOT NULL;
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys AS FK
    WHERE FK.name = 'FK_FiberServiceCostSummaryReportInvoiceFileTypes_Templates'
      AND FK.parent_object_id = OBJECT_ID('dbo.FiberServiceCostSummaryReportInvoiceFileTypes')
)
BEGIN
    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        WITH CHECK ADD CONSTRAINT FK_FiberServiceCostSummaryReportInvoiceFileTypes_Templates
            FOREIGN KEY (FiberServiceCostSummaryReportInvoiceFileTemplateId)
            REFERENCES dbo.FiberServiceCostSummaryReportInvoiceFileTemplates (FiberServiceCostSummaryReportInvoiceFileTemplateId);

    ALTER TABLE dbo.FiberServiceCostSummaryReportInvoiceFileTypes
        CHECK CONSTRAINT FK_FiberServiceCostSummaryReportInvoiceFileTypes_Templates;
END;
GO
