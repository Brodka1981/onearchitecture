USE ArubaConfig

set XACT_ABORT on
begin tran
GO   

DECLARE @ServiceName varchar(255)
DECLARE @ARUBA varchar(50) = 'Aruba'
DECLARE @CompanyId int = 1
DECLARE @ParameterName varchar(255)
DECLARE @ParameterValue varchar(50)

-- Aggiungo i parametri per il servizio pay_order_sso_crypt (carrelli microsoft365, esecurity)
SET @ServiceName = 'pay_order_sso_crypt'


SET @ParameterName = 'enc'
SET @ParameterValue = '1'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL


SET @ParameterName = 'Lang'
SET @ParameterValue = 'IT'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL


SET @ParameterName = 'Crypt'
SET @ParameterValue = '%Crypt%'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL




-- Aggiungo i parametri per il servizio pay_order (pagamento customer area)
SET @ServiceName = 'pay_order'


SET @ParameterName = 'enc'
SET @ParameterValue = '1'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL


SET @ParameterName = 'Lang'
SET @ParameterValue = 'IT'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL


SET @ParameterName = 'Crypt'
SET @ParameterValue = '%Crypt%'

EXEC AddOrUpdate_SSODestinationParameters @ServiceName, @CompanyId, @ARUBA, NULL, @ARUBA, @ParameterName, @ParameterValue, NULL
GO

COMMIT