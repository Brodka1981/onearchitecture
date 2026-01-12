USE [ArubaConfig]
GO

SET XACT_ABORT ON

BEGIN TRAN

update SSODestinationServices set DestinationUrl = 'https://manageserverdedicati.aruba.it/ToSDRenew.aspx?paramCrypt=%tipoServer%|%login%|%SsoToken%|%idServer%|%idOrdine%|%idOfferta%' WHERE ServiceName = 'customerarea_SD'
    
COMMIT
GO
