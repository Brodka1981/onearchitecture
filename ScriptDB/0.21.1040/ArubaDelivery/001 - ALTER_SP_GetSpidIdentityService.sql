USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetSpidIdentityService')
    DROP PROCEDURE [dbo].[GetSpidIdentityService]
GO

CREATE PROCEDURE [dbo].[GetSpidIdentityService]
	@ServiceId INT = NULL,
	@CustomerId INT = NULL,
    @SpidIdentityId NVARCHAR(100) = NULL,
	@IncludeDeleted BIT = 0,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

SET NOCOUNT ON

	/* SE nessuno dei due parametri � stato valorizzato si restituisce un errore */
	IF @ServiceId IS NULL AND @CustomerId IS NULL AND @SpidIdentityId IS NULL BEGIN		
		SET @errorDesc = 'Either ServiceId, CustomerId or SpidIdentityId can be null, but not all.'
		SET @returnValue = -1
		RETURN
	END

	IF 0=1 Begin
		SELECT    srv.[ServiceID]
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
				, spididsrv.[IdentificationTypeId] AS [SpidIdentificationTypeId]
				, spididsrv.[IdentityId] AS [SpidIdentityId]
				, spididsrv.[EncryptedIdentityId] AS [SpidEncryptedIdentityId] 
				, spidid.[Code] AS [SpidIdentificationTypeCode]
				, spidid.[Description] AS [SpidIdentificationTypeDescription]
				, spididt.[Code] AS [SpidIdentityTypeCode]
				, spididt.[Description] AS [SpidIdentityTypeDescription] 
			FROM [SpidIdentityServices] AS spididsrv
			JOIN [Services] AS srv ON srv.ServiceID = spididsrv.ServiceId
			JOIN [SpidIdentificationTypes] AS spidid ON spidid.Id = spididsrv.IdentificationTypeId
			JOIN [SpidIdentityTypes] AS spididt ON spididt.Id = spididsrv.IdentityServiceTypeId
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
	SELECT    srv.[ServiceID]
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
			, spididsrv.[IdentificationTypeId] AS [SpidIdentificationTypeId]
			, spididsrv.[IdentityId] AS [SpidIdentityId]
			, spididsrv.[EncryptedIdentityId] AS [SpidEncryptedIdentityId] 
			, spidid.[Code] AS [SpidIdentificationTypeCode]
			, spidid.[Description] AS [SpidIdentificationTypeDescription]
			, spididt.[Code] AS [SpidIdentityTypeCode]
			, spididt.[Description] AS [SpidIdentityTypeDescription] 
	FROM    [SpidIdentityServices] AS spididsrv
	JOIN    [Services] AS srv ON srv.ServiceID = spididsrv.ServiceId
	JOIN    [SpidIdentificationTypes] AS spidid ON spidid.Id = spididsrv.IdentificationTypeId
	JOIN    [SpidIdentityTypes] AS spididt ON spididt.Id = spididsrv.IdentityServiceTypeId
	WHERE   1=1'

	Set @Filters = ' AND ('+Cast(@IncludeDeleted as varchar) + ' = 1 OR srv.ServiceStatusID <> 10) ';

	if (@ServiceId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND spididsrv.[ServiceId] = ' + CAST(@ServiceId as varchar)
	End
	if (@CustomerId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND srv.[CustomerId] = ' + CAST(@CustomerId as varchar)
	End
    if (@SpidIdentityId IS NOT NULL) Begin
		Set @Filters = @Filters + ' AND spididsrv.[IdentityId] = ''' + CAST(@SpidIdentityId as varchar) + ''''
	End

	Set @Query = @Query + @Filters;

	exec sp_executesql @Query 

	SET @returnValue = 1

END
GO