USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeOffice365Status]    Script Date: 04/14/2015 10:24:30 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'ChangeOffice365Status')
	DROP PROCEDURE dbo.[ChangeOffice365Status]
GO

CREATE PROCEDURE [dbo].[ChangeOffice365Status]
	@ServiceID INT,
	@ServiceStatusID INT,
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
	set  ExpiresOnUtc = IsNull(@ExpiresOnUtc, ExpiresOnUtc),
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
GO


