USE [ArubaConfig]
GO

SET XACT_ABORT ON

BEGIN TRAN

UPDATE SSODestinationServices
SET DestinationUrl = 'http://assistenza.aruba.it/'
WHERE ServiceName = 'customercare'
    
COMMIT
GO
