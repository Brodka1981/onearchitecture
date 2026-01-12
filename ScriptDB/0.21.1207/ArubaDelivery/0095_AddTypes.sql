USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

DECLARE @OF_ProviderId INT = 1;
DECLARE @FW_ProviderId INT = 2;
DECLARE @MN_ProviderId INT = 3;

DECLARE @ClassNamespace VARCHAR(100) = 'Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations.';

DECLARE @Id INT = 1;


-- OF
IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_AB_CPE')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_AB_CPE', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_AB_FTTH')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_AB_FTTH', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_AB_ServiziAggiuntivi')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_AB_ServiziAggiuntivi', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_AB_Vendita')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_AB_Vendita', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_CD_Assurance')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_CD_Assurance', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_CD_CPE')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_CD_CPE', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_CD_FTTH')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_CD_FTTH', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'OF_OpenStream_CD_ServiziAggiuntivi')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @OF_ProviderId, 'OF_OpenStream_CD_ServiziAggiuntivi', '')
    SELECT @Id = @Id + 1
END


-- Non-OF
IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'FW_FatturaUnica')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @FW_ProviderId, 'FW_FatturaUnica', '')
    SELECT @Id = @Id + 1
END

IF NOT EXISTS (SELECT * FROM dbo.PassiveInvoiceTypes WHERE [Name] = 'MN_FatturaUnica')
BEGIN
	INSERT INTO dbo.PassiveInvoiceTypes (PassiveInvoiceTypeId, PassiveInvoiceProviderId, [Name], EtlClassName)
        VALUES (@Id, @MN_ProviderId, 'MN_FatturaUnica', '')
    SELECT @Id = @Id + 1
END


-- ETL class names
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamABCPE' WHERE [Name] = 'OF_OpenStream_AB_CPE'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamABFTTH' WHERE [Name] = 'OF_OpenStream_AB_FTTH'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamABServiziAggiuntivi' WHERE [Name] = 'OF_OpenStream_AB_ServiziAggiuntivi'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamABVendita' WHERE [Name] = 'OF_OpenStream_AB_Vendita'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamCDAssurance' WHERE [Name] = 'OF_OpenStream_CD_Assurance'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamCDCPE' WHERE [Name] = 'OF_OpenStream_CD_CPE'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamCDFTTH' WHERE [Name] = 'OF_OpenStream_CD_FTTH'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'OFOpenStreamCDServiziAggiuntivi' WHERE [Name] = 'OF_OpenStream_CD_ServiziAggiuntivi'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'FWFatturaUnica' WHERE [Name] = 'FW_FatturaUnica'
UPDATE dbo.PassiveInvoiceTypes SET EtlClassName = @ClassNamespace + 'MNFatturaUnica' WHERE [Name] = 'MN_FatturaUnica'
