set XACT_ABORT on
begin tran
go

USE ArubaMessageBroker
GO

-- ReloadConfigCache
if not exists (select 1 from ReloadConfigCache where ReloadConfigCacheID = 1) begin
	insert into ReloadConfigCache (ReloadConfigCacheID, ReloadCacheKey) values (1, '1')
end


-- MapperWebApiWorkflow (USP_AddOrUpdate_MapperWebApiWorkflow @Controller, @Action, @CompanyID, @WorkflowClassAssembly, @WorkflowClassName)
exec USP_AddOrUpdate_MapperWebApiWorkflow 'SubConservation', 'LoginDocFlyUser', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.DocFly.WFDocFlyLogin'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'SubConservation', 'SaveDocFlyImportSubConservationService', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.DocFly.WFDocFlySaveImportSubConservationService'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'SubConservation', 'CreateSubConservationServicesDocFlyImport', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.DocFly.WFCreateSubConservationServicesDocFlyImport'

exec USP_AddOrUpdate_MapperWebApiWorkflow 'SubConservation', 'DisableSubConservationServicesDocFlyImport', 1, 'Aruba.Workflow.ESecurity', 'Aruba.Workflow.ESecurity.DocFly.WFDisableSubConservationServicesDocFlyImport'



-- Force cache refresh
update ReloadConfigCache set ReloadCacheKey = convert(varchar(50), getdate(), 126) where ReloadConfigCacheID = 1
GO

commit
go