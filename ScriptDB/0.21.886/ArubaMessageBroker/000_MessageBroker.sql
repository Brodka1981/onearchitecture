USE ArubaMessageBroker
GO

SET XACT_ABORT ON
BEGIN TRANSACTION
GO

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'LicensePlesk', 'PostCreateLicensePlesk', 1, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFCreateProcessPleskLicense'

EXEC USP_AddOrUpdate_MapperWebApiWorkflow 'LicensePlesk', 'PostTerminateLicensePlesk', 1, 'Aruba.Workflow.ArubaWF.DcServices', 'Aruba.Workflow.ArubaWF.DcServices.WFCreateProcessPleskLicense'

GO

COMMIT 

EXEC USP_Infrastructure_PutReloadConfigCacheUpdate
GO