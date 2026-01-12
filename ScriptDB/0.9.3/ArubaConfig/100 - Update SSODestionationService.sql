USE [ArubaConfig]
GO

SET XACT_ABORT ON

BEGIN TRAN

UPDATE SSODestinationServices
SET DestinationUrl = 'https://hosting.aruba.it/Domini/pay.asp?idordine=%orderId%'
WHERE ServiceName = 'pay_order_creditcard'

UPDATE SSODestinationServices
SET DestinationUrl = 'https://cart.aruba.it/Start/Aruba/DedicatedServerRenew/it/'
WHERE ServiceName = 'cartdedicatedserversrenew'
    
COMMIT
GO
