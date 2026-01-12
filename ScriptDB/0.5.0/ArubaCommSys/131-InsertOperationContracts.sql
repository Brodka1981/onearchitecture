
if((select count(*) from [LEGL_OperationContracts] where contractid in (select contractid from legl_contracts where contractcode in ('PRV-CONS','PRV-INFO')))=0)
begin
INSERT INTO [dbo].[LEGL_OperationContracts]([ContractID],[ServiceName],[OperationName],[RelativeIndex],[IsMandatory],[IsPreselected],[IsLinkOnly],[AvailableOptions])
select ContractID, 'Customer' as ServiceName, 'Post' as OperationName, 1 as relativeindex,1 as ismandatory,0 as ispreselected,0 as islinkonly,null as availableoptions from legl_contracts where ContractCode = 'PRV-CONS'
INSERT INTO [dbo].[LEGL_OperationContracts]([ContractID],[ServiceName],[OperationName],[RelativeIndex],[IsMandatory],[IsPreselected],[IsLinkOnly],[AvailableOptions])
select ContractID, 'Customer' as ServiceName, 'Post' as OperationName, 1 as relativeindex,1 as ismandatory,0 as ispreselected,0 as islinkonly,null as availableoptions from legl_contracts where ContractCode = 'PRV-INFO'
end

