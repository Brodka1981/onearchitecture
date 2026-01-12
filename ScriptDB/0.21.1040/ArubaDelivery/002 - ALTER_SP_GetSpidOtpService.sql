USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetSpidOtpService')
    DROP PROCEDURE [dbo].[GetSpidOtpService]
GO

CREATE PROCEDURE [dbo].[GetSpidOtpService]
	@ServiceId INT = NULL,
	@CustomerId INT = NULL,
    @ParentServiceId INT = NULL,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON

	/* SE nessuno dei parametri è stato valorizzato si restituisce un errore */
	IF @ServiceId IS NULL AND @CustomerId IS NULL AND @ParentServiceId IS NULL BEGIN		
		SET @errorDesc = 'Either ServiceId, CustomerId or ParentServiceId can be null, but not all.'
		SET @returnValue = -1
		RETURN
	END

	IF 0=1 Begin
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
		WHERE 0=1;
	End

	Declare @Query as nvarchar(max) = '';
	Declare @Filters as nvarchar(500) = '';

	/*
	Si � reso necessario modificare la query in questo modo poich�, in base ai parametri valorizzati, l'execution plan memorizzato potrebbe non essere valido e, 
	di conseguenza, gli indici utilizzati non sono quelli che effettivamente servono. 
	Questo si verifica poich� utilizzando la sintassi:
	"where @ServiceId  IS NULL or srv.[ServiceId]  = @ServiceId
	   and @CustomerId IS NULL or srv.[CustomerId] = @CustomerId"
	 sql memorizza il primo execution plan che � sicuramente differente in base al passaggio o meno di uno dei due valori NULL per una nuova esecuzione della query
	*/

	Set @Query = '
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
	WHERE   1=1'

	Set @Filters = ' AND ('+Cast(@IncludeDeleted as varchar) + ' = 1 OR srv.ServiceStatusID <> 10) ';

	if (@ServiceId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND spidotpsrv.[ServiceId] = ' + CAST(@ServiceId as varchar)
	End
	if (@CustomerId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND srv.[CustomerId] = ' + CAST(@CustomerId as varchar)
	End
    if (@ParentServiceId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND srv.[ParentServiceId] = ' + CAST(@ParentServiceId as varchar)
	End

	Set @Query = @Query + @Filters;

	exec sp_executesql @Query 

	SET @returnValue = 1

END
GO