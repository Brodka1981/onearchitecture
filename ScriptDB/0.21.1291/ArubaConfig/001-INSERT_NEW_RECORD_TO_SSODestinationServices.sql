SET XACT_ABORT ON
BEGIN TRANSACTION
go

USE ArubaConfig
go

DECLARE @NewServiceName VARCHAR(255)
DECLARE @NewDestinationHttpMethod VARCHAR(255)
DECLARE @NewDestinationUrl VARCHAR(255)

SET @NewServiceName = 'customerareassosec'
SET @NewDestinationHttpMethod = 'POST'
SET @NewDestinationUrl = 'https://customerarea.aruba.it'

IF NOT EXISTS ( select * from ArubaConfig.dbo.SSODestinationServices where ServiceName = @NewServiceName and DestinationHttpMethod = @NewDestinationHttpMethod)
BEGIN
    INSERT INTO ArubaConfig.dbo.SSODestinationServices
    (ServiceName, CompanyID, CompanyCode, BrandID, BrandCode, DestinationHttpMethod, DestinationUrl, RequiredBrandCodes, RequiredSubjectTypes, RequiredRoles, CloudCompanyID)
    VALUES(@NewServiceName, 1, 'ARUBA', NULL, 'Aruba', @NewDestinationHttpMethod, @NewDestinationUrl, NULL, NULL, NULL, NULL);
END

COMMIT
go
