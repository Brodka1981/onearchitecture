USE [ArubaDelivery]
GO

CREATE OR ALTER PROCEDURE OneArch_SetOffice365InternalCerberoTenants
    @PartnerCenterCustomerId NVARCHAR(100)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Office365InternalCerberoTenants WHERE PartnerCenterCustomerId = @PartnerCenterCustomerId)
    BEGIN
        INSERT INTO Office365InternalCerberoTenants (PartnerCenterCustomerId)
        VALUES (@PartnerCenterCustomerId)
    END
END
GO
