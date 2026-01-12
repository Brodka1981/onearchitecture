USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSpidOtpService')
    DROP PROCEDURE [dbo].[GetSpidOtpService]
GO

CREATE PROCEDURE [dbo].[GetSpidOtpService]
	@ServiceId INT = NULL,
	@CustomerId INT = NULL,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON

	IF @ServiceId IS NULL AND @CustomerId IS NULL BEGIN		
		SET @errorDesc = 'Either ServiceId or CustomerId can be null, but not both.'
		SET @returnValue = -1
		RETURN
	END

    SELECT   srv.[ServiceID]
		   , srv.[ParentServiceID]
		   , srv.[CompanyID]
		   , srv.[CustomerID]
		   , srv.[ProvisioningTypeID]
		   , srv.[ActivatedOnUtc]
		   , srv.[ExpiresOnUtc]
		   , srv.[DeactivatedOnUtc]
		   , srv.[ClassOfServiceID]
		   , srv.[Quantity]
		   , srv.[ServiceStatusID]
		   , srv.[OrderID]
		   , srv.[SuspendedOnUtc]
		   , spidotptype.Code AS [SpidOtpCode]
		   , spidotpsrv.[Duration] AS [SpidOtpDuration]
		   , spidotpsrv.[Quantity] AS [SpidOtpQuantity]
		   , spidotpsrv.[OTPServiceTypeId] AS [SpidOtpServiceTypeId]
           , spidotpsrv.[CredentialId] as [CredentialID]
		   , spidotptype.[Description] AS [SpidOtpDescription]
     FROM    [SpidOTPServices] AS spidotpsrv
     JOIN    [SpidOTPTypes] AS spidotptype ON spidotptype.Id = spidotpsrv.OTPServiceTypeId
     JOIN    [Services] AS srv ON srv.ServiceID = spidotpsrv.ServiceId
    WHERE    (@ServiceId IS NULL OR spidotpsrv.[ServiceId] = @ServiceId)
	  AND    (@CustomerId IS NULL OR srv.[CustomerId] = @CustomerId)
	  AND    (@IncludeDeleted = 1 OR srv.ServiceStatusID <> 10)

	SET @returnValue = 1

END
GO
