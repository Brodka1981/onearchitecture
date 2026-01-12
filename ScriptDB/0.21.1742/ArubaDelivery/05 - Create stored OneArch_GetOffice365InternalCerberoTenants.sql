USE [ArubaDelivery]
GO

CREATE OR ALTER PROCEDURE OneArch_GetOffice365InternalCerberoTenants
    @PartnerCenterCustomerId NVARCHAR(100)
AS
BEGIN
    SELECT TOP 1 PartnerCenterCustomerId, InternalCerberoTenantID
    FROM Office365InternalCerberoTenants
    WHERE PartnerCenterCustomerId = @PartnerCenterCustomerId
END
GO
