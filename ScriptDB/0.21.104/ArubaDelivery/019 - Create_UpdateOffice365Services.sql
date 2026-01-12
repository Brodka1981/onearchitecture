use ArubaDelivery
go

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'UpdateOffice365Services') AND type in (N'P', N'PC'))
BEGIN
	DROP PROCEDURE UpdateOffice365Services
END
GO

CREATE PROCEDURE UpdateOffice365Services
	@ServiceID int,
	@DomainConfigurationTypeID int,
	@CustomerAdminUserName nvarchar(100),
	@PrimaryDomainName varchar(100)
AS
BEGIN

	-- HISTORIZE SERVICE
	DECLARE @HistoryBy VARCHAR(50) = 'UpdateOffice365Services' 
	EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

	UPDATE Office365Services
	SET DomainConfigurationTypeID = @DomainConfigurationTypeID,
	    CustomerAdminUserName = @CustomerAdminUserName, 
	    PrimaryDomainName = @PrimaryDomainName
	WHERE ServiceID = @ServiceID
END
GO
