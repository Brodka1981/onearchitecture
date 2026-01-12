USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoicesProvisioning')
    DROP PROCEDURE [dbo].[GetFiberServiceVoicesProvisioning]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceVoicesProvisioning]

AS
BEGIN

	DECLARE @ProvisioningType_FiberActivated INT = 1;
	DECLARE @ProvisioningType_FiberMigration_VoiceProvisionReady INT = 2;
	DECLARE @ProvisioningType_VoiceActivating INT = 3;
	DECLARE @ProvisioningType_VoiceActivated INT = 4;
	DECLARE @ProvisioningType_VoiceToBeDeactivate INT = 5;
	DECLARE @ProvisioningType_VoiceDocumentValidation INT = 6;
	DECLARE @ProvisioningType_VoiceNPStatusChange INT = 7;
	DECLARE @ProvisioningType_VoiceManualActivation INT = 90;

	DECLARE @WorkOrderType_FiberActivation INT = 1;
	DECLARE @WorkOrderType_MigrationInO2o INT = 5
	DECLARE @WorkOrderType_VoiceActivation INT = 13;

	DECLARE @WorkOrderStatus_ActivationCompleted INT = 9;

	DECLARE @EventType_ActivationAccepted INT = 4;

	DECLARE @ConnectivityServiceStatus_Activating INT = 2;
	DECLARE @ConnectivityServiceStatus_Active INT = 5;

	DECLARE @ServiceStatus_Activating INT = 1;
	DECLARE @ServiceStatus_Active INT = 2;
	DECLARE @ServiceStatus_ToBeDeactivated INT = 22;
	DECLARE @ServiceStatus_ActivationNotStarted INT = 24;
	DECLARE @ServiceStatus_ProvisioningReady INT = 26;

	DECLARE @ProvisioningStatus_Waiting INT = 0;
	DECLARE @ProvisioningStatus_Activating INT = 1;
	DECLARE @ProvisioningStatus_ActivationSuccess INT = 2;
	DECLARE @ProvisioningStatus_ActivationError INT = 3;
	DECLARE @ProvisioningStatus_DocumentsValidating INT = 4;
	DECLARE @ProvisioningStatus_DocumentsValid INT = 5;
	DECLARE @ProvisioningStatus_DocumentsNotValid INT = 6;
	DECLARE @ProvisioningStatus_DeactivationError INT = 10;
	DECLARE @ProvisioningStatus_Manual INT = 99;

	DECLARE @VoiceActivationType_New INT = 1;
	DECLARE @VoiceActivationType_Migration INT = 2;

	DECLARE @RequestedFrom_Cart INT = 1;
	DECLARE @RequestedFrom_CA INT = 2;

	DECLARE @DocumentStatus_Incomplete INT = 1;
	DECLARE @DocumentStatus_ToValidate INT = 2;
	DECLARE @DocumentStatus_Valid INT = 3;

	SELECT tmp.ServiceId, tmp.ProvisioningType
		FROM (

			-- Fiber service activated (WorkOrder activating, with ACS configured)
			-- ST-internoD = Attiva -> WO Attivazione in corso, con ACS configurato, linea dati in Activating
			SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_FiberActivated AS ProvisioningType
				FROM FiberServices fs
				JOIN Services s ON s.ServiceId = fs.ServiceID
				JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId=fs.FiberServiceActivationTypeId
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_FiberActivation
					AND fswo.FiberServiceWorkOrderStatusId=@WorkOrderStatus_ActivationCompleted AND fswo.IsAcsProcessed=1
				WHERE fs.ConnectivityServiceStatusId = @ConnectivityServiceStatus_Activating
					AND	(fsas.ServiceStatusId = @ServiceStatus_ProvisioningReady -- Casi 1, 2, 6
						OR (fsas.ServiceStatusId = @ServiceStatus_Activating
							AND fsat.IsMigration = 1
							AND fsv.FiberServiceVoiceActivationTypeId = @VoiceActivationType_Migration
							AND fsv.RequestedFrom = @RequestedFrom_Cart
						) -- Caso 5
					)

			UNION

			-- Fiber migration (OLO2OLO phase 1 started) and Voice portability (send_prenotification)
			-- Change start OLO2OLO phase 1, start when Document isValid and Voice portability (send_prenotification)
			SELECT fs.ServiceId, fsas.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_FiberMigration_VoiceProvisionReady AS ProvisioningType
				FROM FiberServices fs
				JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId = fs.FiberServiceActivationTypeId
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN FiberServiceMigrations fsm ON fsm.FiberServiceId=fs.ServiceId AND fsm.FiberServiceMigrationTypeId=1 -- Migration In
				JOIN ServiceCustomerDocuments scd ON scd.ServiceCustomerDocumentId=fs.ServiceCustomerDocumentId
				LEFT JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_FiberActivation AND fswo.IsFinalized=0
				LEFT JOIN FiberServiceOperations fso ON fso.FiberServiceWorkOrderId=fswo.FiberServiceWorkOrderId AND fso.FiberServiceEventTypeId=@EventType_ActivationAccepted -- OrderCodeWholesale
				WHERE fsat.IsMigration = 1 -- DM
					AND fsv.FiberServiceVoiceActivationTypeId = @VoiceActivationType_Migration -- VP
					--AND fsm.RequestOrderCode IS NOT NULL -- OLO2OLO Phase 1 started
					AND scd.ServiceCustomerDocumentStatusId = @DocumentStatus_Valid
					AND (
						(fsas.ServiceStatusId = @ServiceStatus_ProvisioningReady)
						OR (fsas.ServiceStatusId = @ServiceStatus_Activating
							AND fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Activating
							AND fso.FiberServiceOperationId IS NOT NULL
						)
					)

			UNION

			-- Main Voice activation flow
			SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceActivating AS ProvisioningType
				FROM FiberServices fs
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN ServiceCustomerDocuments scd ON scd.ServiceCustomerDocumentId=fs.ServiceCustomerDocumentId
				WHERE (
						fsas.ServiceStatusId = @ServiceStatus_Activating
						AND fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Activating
						AND fs.ConnectivityServiceStatusId IN (@ConnectivityServiceStatus_Activating, @ConnectivityServiceStatus_Active)
						AND (scd.ServiceCustomerDocumentStatusId = @DocumentStatus_Valid
							OR (scd.ServiceCustomerDocumentStatusId IN (@DocumentStatus_Incomplete, @DocumentStatus_ToValidate) AND scd.ServiceCustomerDocumentMISEStatusId IS NOT NULL) -- MISE AttachmentB
						)
					) -- Activating/Activating and fiber document validated
					OR (
						fsv.RequestedFrom = @RequestedFrom_CA
						AND fsas.ServiceStatusId = @ServiceStatus_ProvisioningReady
						AND fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Waiting
					) -- From CA Ready/Waiting

			UNION

			-- Voice activated (WorkOrder finalization, order creation if needed)
			SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceActivated AS ProvisioningType
				FROM FiberServices fs
				JOIN Services s ON s.ServiceId = fs.ServiceID
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.OrderCodeOLO='Voice_'+CAST(fsv.FiberServiceAdditionalServiceId AS VARCHAR)+'A'
					AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_VoiceActivation AND fswo.IsFinalized=0
				WHERE fsas.ServiceStatusId = @ServiceStatus_Active
					AND fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_ActivationSuccess

			UNION

			-- Voice deactivation flow
			SELECT fs.ServiceId, fsas.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceToBeDeactivate AS ProvisioningType
				FROM FiberServices fs
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				WHERE fsas.ServiceStatusId = @ServiceStatus_ToBeDeactivated
					AND fsas.DeactivationScheduledOnUtc <= GETUTCDATE()

			UNION

			-- MessageNet NP document validation polling
			SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceDocumentValidation AS ProvisioningType
				FROM FiberServices fs
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.OrderCodeOLO='Voice_'+CAST(fsv.FiberServiceAdditionalServiceId AS VARCHAR)+'A'
					AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_VoiceActivation AND fswo.IsFinalized=0
				WHERE fsv.FiberServiceVoiceProvisioningStatusId IN (@ProvisioningStatus_DocumentsValidating, @ProvisioningStatus_DocumentsNotValid)

			UNION

			-- MessageNet NP status change polling
			SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceNPStatusChange AS ProvisioningType
				FROM FiberServices fs
				JOIN FiberServiceActivationTypes fsat ON fsat.FiberServiceActivationTypeId=fs.FiberServiceActivationTypeId
				JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
				JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.OrderCodeOLO='Voice_'+CAST(fsv.FiberServiceAdditionalServiceId AS VARCHAR)+'A'
					AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_VoiceActivation AND fswo.IsFinalized=0
				WHERE fsv.FiberServiceVoiceActivationTypeId = @VoiceActivationType_Migration
					AND (fsv.FiberServiceVoiceProvisioningStatusId IN (@ProvisioningStatus_DocumentsValidating, @ProvisioningStatus_DocumentsValid, @ProvisioningStatus_DocumentsNotValid)
						OR (fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Activating AND fsas.ServiceStatusId = @ServiceStatus_Activating) -- Activating
					)

			 UNION

			 -- Voice manual activation for legacy services (old manual flow, pre-this-development/deployment)
			 SELECT fs.ServiceId, fsv.FiberServiceAdditionalServiceId AS VoiceServiceId, @ProvisioningType_VoiceManualActivation AS ProvisioningType
			 	FROM FiberServices fs
			 	JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId=fs.VoiceAdditionalServiceId
				JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=fsas.FiberServiceAdditionalServiceId
			 	JOIN FiberServiceWorkOrders fswo ON fswo.FiberServiceId=fs.ServiceId AND fswo.OrderCodeOLO='Voice_'+CAST(fsv.FiberServiceAdditionalServiceId AS VARCHAR)+'A'
			 		AND fswo.FiberServiceWorkOrderTypeId=@WorkOrderType_VoiceActivation AND fswo.IsFinalized=0
			 	WHERE fsas.ServiceStatusId = @ServiceStatus_Active
					AND fsv.FiberServiceVoiceProvisioningStatusId = @ProvisioningStatus_Manual

		) as tmp
		JOIN FiberServices fs On fs.ServiceId=tmp.ServiceId
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId=tmp.VoiceServiceId
		WHERE (fsv.FiberServiceVoiceProvisioningStatusId <> @ProvisioningStatus_Manual OR tmp.ProvisioningType = @ProvisioningType_VoiceManualActivation)
			AND fsv.FiberServiceVoiceProvisioningStatusId NOT IN (@ProvisioningStatus_ActivationError, @ProvisioningStatus_DeactivationError)
		ORDER BY tmp.ProvisioningType

END
GO
