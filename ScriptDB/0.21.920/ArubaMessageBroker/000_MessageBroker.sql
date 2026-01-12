USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'LicensePlesk', 'PostServerDedicatiRichiesteLicenzePlesk', 1, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFInsertServerDedicatiRichiestePleskLicenses'

GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'LicensePlesk', 'PostServerDedicatiCreateLicensePlesk', 1, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFServerDedicatiCreatePleskLicenses'

GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'LicensePlesk', 'PostSendEmailLicenzePlesk', 1, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFSendEmailPleskLicenses'

GO
       
COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO