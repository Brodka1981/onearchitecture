USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[ChangeOffice365Status]    Script Date: 10/02/2017 10:45:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[ChangeOffice365Status]
	@ServiceID INT,
	@ServiceStatusID INT,
	@Quantity INT,
	@ExpiresOnUtc datetime,
	@ActivationOnUtc datetime,
	@DeactivatedOnUtc datetime, 
	@ProvisionedOnUtc datetime,
	@ProvisionedBy varchar(64),
	@SuspendedOnUtc datetime,
	@UserNameMicrosoft varchar(150)
AS
BEGIN
	begin tran

	DECLARE @CurrentStatusID INT
	SELECT @CurrentStatusID = ServiceStatusID FROM Services WHERE ServiceID = @ServiceID


	-- HISTORIZE SERVICE
	DECLARE @HistoryBy VARCHAR(50) = 'ChangeOffice365Status' 
	EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

	UPDATE Services
	set  Quantity = IsNull(@Quantity, Quantity),
	ExpiresOnUtc = IsNull(@ExpiresOnUtc, ExpiresOnUtc),
	ActivatedOnUtc = IsNull(@ActivationOnUtc, ActivatedOnUtc),
	DeactivatedOnUtc = IsNull(@DeactivatedOnUtc, DeactivatedOnUtc),
	ServiceStatusID = IsNull(@ServiceStatusID,ServiceStatusID),
	SuspendedOnUtc  = IsNull(@SuspendedOnUtc, SuspendedOnUtc)
	where ServiceID = @ServiceID


	UPDATE Office365Services
	SET ProvisionedOnUtc = IsNull(@ProvisionedOnUtc,ProvisionedOnUtc), 
	    ProvisionedBy = IsNull(@ProvisionedBy,ProvisionedBy),
	    UserNameMicrosoft = IsNull(@UserNameMicrosoft,UserNameMicrosoft)
	WHERE ServiceID = @ServiceID


	IF @ServiceStatusID IS NOT NULL AND @CurrentStatusID <> @ServiceStatusID
	BEGIN
		UPDATE Services SET ModifiedOnUtc = GETUTCDATE() WHERE ServiceID = @ServiceID
	END
	
	COMMIT
END

