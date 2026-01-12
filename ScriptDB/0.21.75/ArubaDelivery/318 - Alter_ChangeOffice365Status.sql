USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeOffice365Status')
   EXEC('CREATE PROCEDURE ChangeOffice365Status AS BEGIN SET NOCOUNT ON; END')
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
	
	UPDATE [dbo].[Services] 
	set  Quantity = IsNull(@Quantity, Quantity),
	ExpiresOnUtc = IsNull(@ExpiresOnUtc, ExpiresOnUtc),
	ActivatedOnUtc = IsNull(@ActivationOnUtc, ActivatedOnUtc),
	DeactivatedOnUtc = IsNull(@DeactivatedOnUtc, DeactivatedOnUtc),
	ServiceStatusID = IsNull(@ServiceStatusID,ServiceStatusID),
	SuspendedOnUtc  = IsNull(@SuspendedOnUtc, SuspendedOnUtc)
	where ServiceID = @ServiceID


	UPDATE [dbo].[Office365Services]
	SET ProvisionedOnUtc = IsNull(@ProvisionedOnUtc,ProvisionedOnUtc), 
	    ProvisionedBy = IsNull(@ProvisionedBy,ProvisionedBy),
	    UserNameMicrosoft = IsNull(@UserNameMicrosoft,UserNameMicrosoft)
	WHERE ServiceID = @ServiceID
	
	commit
END

