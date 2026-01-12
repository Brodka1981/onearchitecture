USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceInActivation')
    DROP PROCEDURE [dbo].[GetFiberServiceInActivation]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceInActivation]
(
    @ConnectivityStatusIds VARCHAR(MAX) = NULL,
	@InternalStatusIds VARCHAR(MAX) = NULL,
	@IsActivationAppointmentDateConfirmed BIT = NULL,
	@SortBy VARCHAR(50) = NULL,
	@SortMode VARCHAR(4) = NULL,
	@CurrentPage INT = NULL,
	@PageSize INT = NULL,
	@TotalRecord INT = NULL OUTPUT
)
AS
BEGIN

DECLARE @ConnectivityStatuses TABLE
(
    StatusId INT
)
INSERT INTO @ConnectivityStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@ConnectivityStatusIds, ','))
	    
DECLARE @InternalStatuses TABLE
(
    StatusId INT
)
INSERT INTO @InternalStatuses (StatusId) (SELECT * FROM [dbo].[fn_SplitString](@InternalStatusIds, ','))

DECLARE @FiberServiceOperationInActivationSuspended TABLE
(
   FiberServiceOperationId INT,
   FiberServiceId INT,
   RequestNotificationDateUtc DATETIME,
   RequestPayload NVARCHAR(max),
   RequestReasonCode VARCHAR(50),
   RequestReasonMessage NVARCHAR(255)
);

DECLARE @FiberServiceOperationInActivationFailed TABLE
(
   FiberServiceOperationId INT,
   FiberServiceId INT,
   RequestNotificationDateUtc DATETIME,
   RequestPayload NVARCHAR(max),
   RequestReasonCode VARCHAR(50),
   RequestReasonMessage NVARCHAR(255)
);

INSERT INTO @FiberServiceOperationInActivationSuspended (FiberServiceOperationId, FiberServiceId, RequestNotificationDateUtc, RequestPayload, RequestReasonCode, RequestReasonMessage) (
	SELECT 
		FSO1.FiberServiceOperationId, 
		FSWO1.FiberServiceId,
		FSO1.RequestNotificationDateUtc, 
		FSO1.RequestPayload,
		FSO1.RequestReasonCode,
		FSO1.RequestReasonMessage
	FROM
		FiberServiceOperations FSO1 
		JOIN FiberServiceWorkOrders FSWO1 ON FSO1.FiberServiceWorkOrderId = FSWO1.FiberServiceWorkOrderId
	WHERE FSO1.FiberServiceOperationId = (
		SELECT TOP 1 FSO2.FiberServiceOperationId
		FROM FiberServiceOperations FSO2 
			JOIN FiberServiceWorkOrders FSWO2 ON FSO2.FiberServiceWorkOrderId = FSWO2.FiberServiceWorkOrderId
			JOIN FiberServices FS ON FS.ServiceId = FSWO2.FiberServiceId 
			JOIN Services S ON FS.ServiceId = S.ServiceId 
			JOIN FiberServiceEventTypes FSET ON FSET.FiberServiceEventTypeId = FSO2.FiberServiceEventTypeId
		WHERE FSET.Name = 'ActivationSuspended' AND FSO2.ProcessingSuccess = 1 AND FSO2.FiberServiceWorkOrderId = FSO1.FiberServiceWorkOrderId
		AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
		AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
		ORDER BY FSO1.RequestDateUtc DESC
	)
)	

INSERT INTO @FiberServiceOperationInActivationFailed (FiberServiceOperationId, FiberServiceId, RequestNotificationDateUtc, RequestPayload, RequestReasonCode, RequestReasonMessage) (
	SELECT 
		FSO1.FiberServiceOperationId, 
		FSWO1.FiberServiceId,
		FSO1.RequestNotificationDateUtc, 
		FSO1.RequestPayload,
		FSO1.RequestReasonCode,
		FSO1.RequestReasonMessage
	FROM
		FiberServiceOperations FSO1 
		JOIN FiberServiceWorkOrders FSWO1 ON FSO1.FiberServiceWorkOrderId = FSWO1.FiberServiceWorkOrderId
	WHERE FSO1.FiberServiceOperationId = (
		SELECT TOP 1 FSO2.FiberServiceOperationId
		FROM FiberServiceOperations FSO2 
			JOIN FiberServiceWorkOrders FSWO2 ON FSO2.FiberServiceWorkOrderId = FSWO2.FiberServiceWorkOrderId
			JOIN FiberServices FS ON FS.ServiceId = FSWO2.FiberServiceId 
			JOIN Services S ON FS.ServiceId = S.ServiceId 
			JOIN FiberServiceEventTypes FSET ON FSET.FiberServiceEventTypeId = FSO2.FiberServiceEventTypeId
		WHERE FSET.Name = 'LineActivationFailed' AND FSO2.FiberServiceWorkOrderId = FSO1.FiberServiceWorkOrderId
		AND (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
		AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
		ORDER BY FSO1.RequestDateUtc DESC
	)
)	

	SELECT
        @TotalRecord = COUNT(1)
    FROM 
        (SELECT FS.ServiceId
		 FROM FiberServices FS 
			JOIN Services S ON S.ServiceID = FS.ServiceId
			JOIN FiberServiceTypes FST ON FS.FiberServiceType = FST.Id
			JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
			JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
			JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
		WHERE
			(@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
			AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
			AND (@IsActivationAppointmentDateConfirmed IS NULL OR FSDacStatuses.IsConfirmed = @IsActivationAppointmentDateConfirmed)
        ) AS T

	SELECT 
        T.ServiceId,
        T.ContactLastName,
        T.ConnectivityServiceStatusId,
        T.ActivationAppointmentDate,
        T.IsActivationAppointmentDateConfirmed,
        T.RouterTypeId,
        T.Article,
        T.AreaCode,
        T.OrderID,
        T.ActivationRequestDate,
        T.ActivationSuspendedDate,
        T.ActivationSuspendedRequestPayload,
        T.ActivationSuspendedRequestReasonCode,
        T.ActivationSuspendedRequestReasonMessage,
		T.CreatedOnUtc,
		T.ConnectionTypeId,
		T.ProviderId
    FROM
        (SELECT 
            FS.ServiceId, 	
			FS.ContactLastName,
			FS.ConnectivityServiceStatusId,
			FS.ActivationAppointmentDate,
			FSDacStatuses.IsConfirmed AS IsActivationAppointmentDateConfirmed,
			FS.RouterTypeId,
			FST.Description AS Article,
			FS.AreaCode,
			S.OrderID,
			FS.ActivationRequestedOnUtc AS ActivationRequestDate,
			FSOAS.RequestNotificationDateUtc AS ActivationSuspendedDate,
			FSOAS.RequestPayload AS ActivationSuspendedRequestPayload,
			CASE
				WHEN FS.ConnectivityServiceStatusId = 4 THEN FSOAF.RequestReasonCode 
				ELSE FSOAS.RequestReasonCode
			END AS ActivationSuspendedRequestReasonCode,
			CASE
				WHEN FS.ConnectivityServiceStatusId = 4 THEN FSOAF.RequestReasonMessage 
				ELSE FSOAS.RequestReasonMessage
			END AS ActivationSuspendedRequestReasonMessage,
			S.CreatedOnUtc,
			FSCT.FiberServiceConnectionTypeId AS ConnectionTypeId,
			FSProvider.FiberServiceProviderId AS ProviderId,
            ROW_NUMBER() OVER
            (
                ORDER BY
                    CASE WHEN @SortBy IS NULL OR @SortBy = '' THEN FS.ActivationRequestedOnUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationRequestDate' AND @SortMode ='ASC' THEN FS.ActivationRequestedOnUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationRequestDate' AND @SortMode = 'DESC' THEN FS.ActivationRequestedOnUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationSuspendedDate' AND @SortMode = 'ASC' THEN FSOAS.RequestNotificationDateUtc END ASC,
                    CASE WHEN @SortBy = 'ActivationSuspendedDate' AND @SortMode = 'DESC' THEN FSOAS.RequestNotificationDateUtc END DESC,
                    CASE WHEN @SortBy = 'ActivationAppointmentDate' AND @SortMode = 'ASC' THEN FS.ActivationAppointmentDate END ASC,
                    CASE WHEN @SortBy = 'ActivationAppointmentDate' AND @SortMode = 'DESC' THEN FS.ActivationAppointmentDate END DESC
            ) AS RowNum
        FROM FiberServices FS 
			JOIN Services S ON S.ServiceID = FS.ServiceId
			JOIN FiberServiceTypes FST ON FS.FiberServiceType = FST.Id
			JOIN FiberServiceConnectionTypes FSCT ON FSCT.FiberServiceConnectionTypeId = FS.FiberServiceConnectionTypeId
			JOIN FiberServiceProviders FSProvider ON FSProvider.FiberServiceProviderId = FSCT.FiberServiceProviderId
			JOIN FiberServiceActivationAppointmentStatuses FSDacStatuses ON FSDacStatuses.FiberServiceActivationAppointmentStatusId = FS.FiberServiceActivationAppointmentStatusId
			LEFT JOIN @FiberServiceOperationInActivationSuspended FSOAS ON FS.ServiceId = FSOAS.FiberServiceId
			LEFT JOIN @FiberServiceOperationInActivationFailed FSOAF ON FS.ServiceId = FSOAF.FiberServiceId
        WHERE
            (@ConnectivityStatusIds IS NULL OR FS.ConnectivityServiceStatusId IN (SELECT StatusId FROM @ConnectivityStatuses))
			AND (@InternalStatusIds IS NULL OR S.ServiceStatusID IN (SELECT StatusId FROM @InternalStatuses))	
			AND (@IsActivationAppointmentDateConfirmed IS NULL OR FSDacStatuses.IsConfirmed = @IsActivationAppointmentDateConfirmed)
        ) AS T
    WHERE
        (@CurrentPage IS NULL OR (RowNum >= ((@CurrentPage - 1) * @PageSize) + 1))
        AND (@CurrentPage IS NULL OR (RowNum <= ((@CurrentPage) * @PageSize)))
    ORDER BY
        T.RowNum ASC

END