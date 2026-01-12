using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using CommonReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using DTOPI = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel;
using ReadModelPI = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice
{
    public class PassiveInvoiceController : ApiControllerBase
    {
        #region CONFIGURATIONS - Get Configurations

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetFilterDataResponse> GetFilterData(PassiveInvoiceEntryType? entryTypeId = null)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetFilterDataResponse>();

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var providerEnumType = typeof(CommonReadModel.Enums.PassiveInvoiceProvider);
                var entryTypeEnumType = typeof(CommonReadModel.Enums.PassiveInvoiceEntryType);
                var entryModeEnumType = typeof(CommonReadModel.Enums.PassiveInvoiceEntryMode);
                var entryTemporalTypeEnumType = typeof(CommonReadModel.Enums.PassiveInvoiceEntryTemporalType);

                var currencies = commReadModelInterface.GetCurrencies();
                var providers = Enum.GetValues(providerEnumType).Cast<int>();
                var types = deliveryReadModelInterface.PassiveInvoiceGetTypes(null);
                var entryTypes = Enum.GetValues(entryTypeEnumType).Cast<int>();
                var passiveInvoiceTypes = deliveryReadModelInterface.PassiveInvoiceGetTypes(null);
                var exlusions = deliveryReadModelInterface.PassiveInvoiceGetReconciliationExclusions();
                var entryModes = Enum.GetValues(entryModeEnumType).Cast<int>();
                var entryTemporalTypes = Enum.GetValues(entryTemporalTypeEnumType).Cast<int>();

                var entryBoundsStyles = deliveryReadModelInterface.PassiveInvoiceGetEntryBoundsStyles();
                var entryTypeFromDb = deliveryReadModelInterface.PassiveInvoiceGetEntryTypes();

                if (entryTypeId.HasValue)
                {
                    entryTypes = entryTypes.Where(et => (PassiveInvoiceEntryType)et == entryTypeId.Value);
                }

                var result = new ReadModelPI.PassiveInvoiceGetFilterDataResponse
                {
                    Currencies = currencies.Select(x => new ReadModelPI.PassiveInvoiceGetFilterDataCurrency
                    {
                        Id = x.CurrencyID,
                        Name = x.CurrencyCode
                    }).ToList(),

                    Providers = providers.Select(p => new ReadModelPI.PassiveInvoiceGetFilterDataProvider
                    {
                        Id = p,
                        Name = Enum.GetName(providerEnumType, p),
                        Types = types.Where(t => (int)t.PassiveInvoiceProviderId == p)
                            .Select(t => new ReadModelPI.PassiveInvoiceGetFilterDataType
                            {
                                Id = t.PassiveInvoiceTypeId,
                                Name = t.Name
                            }).ToList()
                    }).ToList(),

                    EntryTypes = entryTypes.Select(et =>
                    {
                        var temporalTypeId = entryTypeFromDb.First(t => t.PassiveInvoiceEntryTypeId == et).PassiveInvoiceEntryTemporalTypeId;
                        return new ReadModelPI.PassiveInvoiceGetFilterDataEntryType
                        {
                            Id = et,
                            Name = Enum.GetName(entryTypeEnumType, et),

                            TemporalTypeId = temporalTypeId,
                            ModeIds = temporalTypeId == ReadModel.Enums.PassiveInvoiceEntryTemporalType.Data ? null : entryModes.ToList(),
                            BoundsStyleIds = temporalTypeId == ReadModel.Enums.PassiveInvoiceEntryTemporalType.Data ? null : entryBoundsStyles.Select(bs => bs.PassiveInvoiceEntryBoundsStyleId).ToList(),

                            Entries = null,
                            MatchCriterias = null
                        };
                    }).ToList(),

                    TemplateTypes = passiveInvoiceTypes.Select(x => new ReadModelPI.PassiveInvoiceGetFilterDataTemplateType
                    {
                        Id = x.PassiveInvoiceTypeId,
                        Name = x.Name,
                        ProviderId = (int)x.PassiveInvoiceProviderId
                    }).ToList(),

                    Exclusions = exlusions.Select(ex => new ReadModelPI.PassiveInvoiceGetFilterDataExclusions
                    {
                        Id = ex.PassiveInvoiceReconciliationExclusionId,
                        ShortName = ex.ShortName,
                        Name = ex.Description
                    }).ToList(),

                    TemporalTypes = entryTemporalTypes.Select(tm => new ReadModelPI.PassiveInvoiceGetFilterDataTemporalType
                    {
                        Id = tm,
                        Name = Enum.GetName(entryTemporalTypeEnumType, tm)
                    }).ToList(),

                    EntryModes = entryModes.Select(em => new ReadModelPI.PassiveInvoiceGetFilterDataEntryMode
                    {
                        Id = em,
                        Name = Enum.GetName(entryModeEnumType, em)
                    }).ToList(),

                    EntryBoundsStyles = entryBoundsStyles.Select(ebs => new ReadModelPI.PassiveInvoiceGetFilterDataEntryBoundsStyle
                    {
                        Id = ebs.PassiveInvoiceEntryBoundsStyleId,
                        Name = ebs.Name
                    }).ToList()
                };

                if (entryTypeId.HasValue)
                {
                    var entryType = result.EntryTypes.SingleOrDefault();
                    if (entryType != null)
                    {
                        entryType.Entries = deliveryReadModelInterface.PassiveInvoiceGetEntries(entryTypeId: entryTypeId)
                            .Select(e => new ReadModelPI.PassiveInvoiceGetFilterDataEntry
                            {
                                Id = e.PassiveInvoiceEntryId,
                                Name = $"{e.Code} - {e.Description}",
                                ProviderId = (int)e.PassiveInvoiceProviderId
                            }).ToList();

                        entryType.MatchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriterias(null, entryTypeId, null, null)
                            .Select(mc => new ReadModelPI.PassiveInvoiceGetFilterDataMatchCriteria
                            {
                                Id = mc.PassiveInvoiceMatchCriteriaId,
                                Name = $"{mc.Name} = {mc.Value}",
                                ProviderId = (int)mc.PassiveInvoiceProviderId
                            }).ToList();
                    }
                }

                response.Body = result;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_WORKORDERS_GETWORKORDERSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetCheckCriteriasResponse> GetCheckCriterias([FromUri] int templateId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetCheckCriteriasResponse>();

            try
            {
                if (templateId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTVALID);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateId);

                var checkCriterias = deliveryReadModelInterface.PassiveInvoiceGetCheckCriterias();
                var parameters = deliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaParameters(passiveInvoiceProviderId: template.PassiveInvoiceProviderId);

                response.Body = new ReadModelPI.PassiveInvoiceGetCheckCriteriasResponse
                {
                    CheckCriterias = checkCriterias
                        .Select(checkCriteria => new ReadModelPI.PassiveInvoiceGetCheckCriteriasCheckCriteria
                        {
                            CheckCriteriaId = checkCriteria.PassiveInvoiceCheckCriteriaId,
                            Name = checkCriteria.Name,
                            Description = checkCriteria.Description,
                            IsImplicit = checkCriteria.IsImplicit,

                            Parameters = parameters
                                .Where(parameter => parameter.PassiveInvoiceCheckCriteriaId == checkCriteria.PassiveInvoiceCheckCriteriaId)
                                .Select(parameter =>
                                {
                                    var parameterValues = deliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaParameterValues(passiveInvoiceCheckCriteriaParameterId: parameter.PassiveInvoiceCheckCriteriaParameterId);

                                    return new ReadModelPI.PassiveInvoiceGetCheckCriteriasParameter
                                    {
                                        ParameterId = parameter.PassiveInvoiceCheckCriteriaParameterId,
                                        Name = parameter.Name,
                                        Kind = parameter.Kind,
                                        Values = parameterValues
                                            .Select(parameterValue => new ReadModelPI.PassiveInvoiceIdNamePair
                                            {
                                                Id = parameterValue.PassiveInvoiceCheckCriteriaParameterValueId,
                                                Name = parameterValue.Name
                                            }).ToList()
                                    };
                                })
                                .ToList()
                        }).ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETCHECKCRITERIAS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        #endregion

        #region CONFIGURATIONS - Entry

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetEntriesResponse> GetEntries([FromUri] DTOPI.PassiveInvoiceGetEntriesParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetEntriesResponse>();

            try
            {
                var validator = new GetEntriesValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var entries = deliveryReadModelInterface.PassiveInvoiceGetEntries(parameters.ProviderId, parameters.EntryTypeId, parameters.Code, parameters.Description, parameters.ValidityStart, parameters.ValidityEnd, parameters.UnitPriceStart, parameters.UnitPriceEnd, parameters.CurrencyId);
                response.Body = new ReadModelPI.PassiveInvoiceGetEntriesResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = entries.Count,

                    Rows = entries.Select(entry => MapEntryFromDb(deliveryReadModelInterface, entry))
                        .Skip(parameters.PageSize * parameters.CurrentPage)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETENTRIES);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetEntryResponse> GetEntry(int entryId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetEntryResponse>();
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                if (entryId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYIDNOTSPECIFIED);
                }

                var entry = deliveryReadModelInterface.PassiveInvoiceGetEntry(entryId);
                if (entry == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYNOTEXIST);
                }

                response.Body = MapEntryFromDb(deliveryReadModelInterface, entry);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETENTRY.AddPar(entryId));
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        private ReadModelPI.PassiveInvoiceGetEntryResponse MapEntryFromDb(DELIVERY_ReadModelInterface deliveryReadModelInterface, PassiveInvoiceGetEntry entry)
        {
            return new ReadModelPI.PassiveInvoiceGetEntryResponse
            {
                Id = entry.PassiveInvoiceEntryId,
                ProviderId = entry.PassiveInvoiceProviderId,
                EntryTypeId = entry.PassiveInvoiceEntryTypeId,
                EntryTemporalTypeId = entry.EntryTemporalTypeId,
                EntryModeId = entry.EntryModeId,
                BoundsStyleId = entry.EntryBoundsStyleId,
                Code = entry.Code,
                Description = entry.Description,
                ValidityStart = entry.ValidityStart,
                ValidityEnd = entry.ValidityEnd,
                UnitPrice = entry.UnitPrice,
                CurrencyId = entry.CurrencyId,
                CreatedOnUtc = entry.CreatedOnUtc,
                CreatedByUser = entry.CreatedByUser,
                LastModificationOnUtc = entry.LastModificationOnUtc,
                LastModificationByUser = entry.LastModificationByUser,
                CanEdit = deliveryReadModelInterface.PassiveInvoiceEntryCanEdit(entry.PassiveInvoiceEntryId),
                CanDelete = deliveryReadModelInterface.PassiveInvoiceEntryCanDelete(entry.PassiveInvoiceEntryId)
            };
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceCreateEntryResponse> CreateEntry([FromBody] DTOPI.PassiveInvoiceCreateEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceCreateEntryRequest, ReadModelPI.PassiveInvoiceCreateEntryResponse>(request, new CreateEntryValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceUpdateEntryResponse> UpdateEntry([FromBody] DTOPI.PassiveInvoiceUpdateEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceUpdateEntryRequest, ReadModelPI.PassiveInvoiceUpdateEntryResponse>(request, new UpdateEntryValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceDeleteEntryResponse> DeleteEntry([FromBody] DTOPI.PassiveInvoiceDeleteEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceDeleteEntryRequest, ReadModelPI.PassiveInvoiceDeleteEntryResponse>(request, new DeleteEntryValidator(this));
        }

        #endregion

        #region CONFIGURATIONS - Match Criteria

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetMatchCriteriasResponse> GetMatchCriterias([FromUri] DTOPI.PassiveInvoiceGetMatchCriteriasParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetMatchCriteriasResponse>();

            try
            {
                var validator = new GetMatchCriteriasValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var matchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriterias(parameters.ProviderId, parameters.EntryTypeId, parameters.Name, parameters.Value);
                response.Body = new ReadModelPI.PassiveInvoiceGetMatchCriteriasResponse
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = matchCriterias.Count,

                    Rows = matchCriterias.Select(matchCriteria => MapMatchCriteriaFromDb(deliveryReadModelInterface, matchCriteria))
                        .Skip(parameters.PageSize * parameters.CurrentPage)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETMATCHCRITERIAS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetMatchCriteriaResponse> GetMatchCriteria(int matchCriteriaId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetMatchCriteriaResponse>();
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                if (matchCriteriaId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIAIDNOTSPECIFIED);
                }

                var matchCriteria = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteria(matchCriteriaId);
                if (matchCriteria == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIANOTEXIST);
                }

                response.Body = MapMatchCriteriaFromDb(deliveryReadModelInterface, matchCriteria);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETMATCHCRITERIA.AddPar(matchCriteriaId));
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        private ReadModelPI.PassiveInvoiceGetMatchCriteriaResponse MapMatchCriteriaFromDb(DELIVERY_ReadModelInterface deliveryReadModelInterface, PassiveInvoiceGetMatchCriteria matchCriteria)
        {
            return new ReadModelPI.PassiveInvoiceGetMatchCriteriaResponse
            {
                Id = matchCriteria.PassiveInvoiceMatchCriteriaId,
                ProviderId = matchCriteria.PassiveInvoiceProviderId,
                EntryTypeId = matchCriteria.PassiveInvoiceEntryTypeId,
                Name = matchCriteria.Name,
                Value = matchCriteria.Value,
                CreatedOnUtc = matchCriteria.CreatedOnUtc,
                CreatedByUser = matchCriteria.CreatedByUser,
                LastModificationOnUtc = matchCriteria.LastModificationOnUtc,
                LastModificationByUser = matchCriteria.LastModificationByUser,
                CanEdit = deliveryReadModelInterface.PassiveInvoiceMatchCriteriaCanEdit(matchCriteria.PassiveInvoiceMatchCriteriaId),
                CanDelete = deliveryReadModelInterface.PassiveInvoiceMatchCriteriaCanDelete(matchCriteria.PassiveInvoiceMatchCriteriaId)
            };
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceCreateMatchCriteriaResponse> CreateMatchCriteria([FromBody] DTOPI.PassiveInvoiceCreateMatchCriteriaRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceCreateMatchCriteriaRequest, ReadModelPI.PassiveInvoiceCreateMatchCriteriaResponse>(request, new CreateMatchCriteriaValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceUpdateMatchCriteriaResponse> UpdateMatchCriteria([FromBody] DTOPI.PassiveInvoiceUpdateMatchCriteriaRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceUpdateMatchCriteriaRequest, ReadModelPI.PassiveInvoiceUpdateMatchCriteriaResponse>(request, new UpdateMatchCriteriaValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceDeleteMatchCriteriaResponse> DeleteMatchCriteria([FromBody] DTOPI.PassiveInvoiceDeleteMatchCriteriaRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceDeleteMatchCriteriaRequest, ReadModelPI.PassiveInvoiceDeleteMatchCriteriaResponse>(request, new DeleteMatchCriteriaValidator(this));
        }

        #endregion

        #region CONFIGURATIONS - Template

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetTemplatesResponse> GetTemplates([FromUri] DTOPI.PassiveInvoiceGetTemplatesParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetTemplatesResponse>();

            try
            {
                var validator = new GetTemplatesValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var templates = deliveryReadModelInterface.PassiveInvoiceGetTemplates(parameters.ProviderId, parameters.HasExclusions);
                response.Body = new ReadModelPI.PassiveInvoiceGetTemplatesResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = templates.Count,

                    Rows = templates.Select(template => MapTemplateFromDb(deliveryReadModelInterface, template))
                        .Skip(parameters.PageSize * parameters.CurrentPage)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETENTRIES);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateResponse> GetTemplate(int templateId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateResponse>();

            try
            {
                if (templateId < 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTSPECIFIED);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateId);
                if (template == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
                }

                response.Body = MapTemplateFromDb(deliveryReadModelInterface, template);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETTEMPLATE.AddPar(templateId));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        private ReadModelPI.PassiveInvoiceGetTemplateResponse MapTemplateFromDb(DELIVERY_ReadModelInterface deliveryReadModelInterface, PassiveInvoiceGetTemplate template)
        {
            return new ReadModelPI.PassiveInvoiceGetTemplateResponse
            {
                Id = template.PassiveInvoiceTemplateId,
                ProviderId = template.PassiveInvoiceProviderId,
                TemplateTypeId = template.PassiveInvoiceTypeId,
                CreatedByUser = template.CreatedByUser,
                Description = template.Description,
                LastModificationByUser = template.LastModificationByUser,
                CreatedOnUtc = template.CreatedOnUtc,
                LastModificationOnUtc = template.LastModificationOnUtc,
                Name = template.Name,

                HasEntries = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntries(template.PassiveInvoiceTemplateId).Any(),
                HasExclusions = template.HasExclusions,

                CanAddEntries = deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanAddOrEdit(template.PassiveInvoiceTemplateId),
                CanEdit = deliveryReadModelInterface.PassiveInvoiceTemplateCanEdit(template.PassiveInvoiceTemplateId),
                CanDelete = deliveryReadModelInterface.PassiveInvoiceTemplateCanDelete(template.PassiveInvoiceTemplateId),
                WillResetInvoicesOnTemplateEntryCreation = deliveryReadModelInterface.PassiveInvoiceTemplateShouldResetInvoices(template.PassiveInvoiceTemplateId)
            };
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceCreateTemplateResponse> CreateTemplate([FromBody] DTOPI.PassiveInvoiceCreateTemplateRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceCreateTemplateRequest, ReadModelPI.PassiveInvoiceCreateTemplateResponse>(request, new CreateTemplateValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceUpdateTemplateResponse> UpdateTemplate([FromBody] DTOPI.PassiveInvoiceUpdateTemplateRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceUpdateTemplateRequest, ReadModelPI.PassiveInvoiceUpdateTemplateResponse>(request, new UpdateTemplateValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceDeleteTemplateResponse> DeleteTemplate([FromBody] DTOPI.PassiveInvoiceDeleteTemplateRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceDeleteTemplateRequest, ReadModelPI.PassiveInvoiceDeleteTemplateResponse>(request, new DeleteTemplateValidator(this));
        }

        #endregion

        #region CONFIGURATIONS - Template Entry

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateEntriesResponse> GetTemplateEntries([FromUri] DTOPI.PassiveInvoiceGetTemplateEntriesParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateEntriesResponse>();

            try
            {
                var validator = new GetTemplateEntriesValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var templateEntries = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntries(parameters.TemplateId, parameters.EntryTypeId,
                    parameters.Priority, parameters.Code, parameters.ValidityStart, parameters.ValidityEnd, parameters.UnitPriceStart, parameters.UnitPriceEnd, parameters.ExclusionId);

                response.Body = new ReadModelPI.PassiveInvoiceGetTemplateEntriesResponse
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = templateEntries.Count,

                    Rows = templateEntries.Select(templateEntry => MapTemplateEntryFromDb(deliveryReadModelInterface, templateEntry))
                        .Skip(parameters.PageSize * parameters.CurrentPage)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETTEMPLATEENTRIES);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateEntryResponse> GetTemplateEntry(int templateEntryId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetTemplateEntryResponse>();

            try
            {
                if (templateEntryId < 1)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYIDNOTSPECIFIED);
                }

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var templateEntry = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntry(templateEntryId);

                if (templateEntry == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYNOTEXIST);
                }

                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateEntry.PassiveInvoiceTemplateId);
                if (template == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
                }

                response.Body = MapTemplateEntryFromDb(deliveryReadModelInterface, templateEntry);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETTEMPLATEENTRY.AddPar(templateEntryId));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        private ReadModelPI.PassiveInvoiceGetTemplateEntryResponse MapTemplateEntryFromDb(DELIVERY_ReadModelInterface deliveryReadModelInterface, PassiveInvoiceGetTemplateEntry templateEntry)
        {
            var matchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteriasByTemplateEntryId(templateEntry.PassiveInvoiceTemplateEntryId);
            var checkCriteriaParameters = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntryCheckCriteriaParameters(templateEntry.PassiveInvoiceTemplateEntryId);
            var checkCriteriaParameterValues = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValues(templateEntry.PassiveInvoiceTemplateEntryId);

            return new ReadModelPI.PassiveInvoiceGetTemplateEntryResponse
            {
                Id = templateEntry.PassiveInvoiceTemplateEntryId,

                ProviderId = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateEntry.PassiveInvoiceTemplateId).PassiveInvoiceProviderId,
                TemplateId = templateEntry.PassiveInvoiceTemplateId,
                EntryTypeId = templateEntry.PassiveInvoiceEntryTypeId,

                EntryId = templateEntry.PassiveInvoiceEntryId,
                Code = templateEntry.Code,
                Description = templateEntry.Description,

                ValidityStart = templateEntry.ValidityStart,
                ValidityEnd = templateEntry.ValidityEnd,
                UnitPrice = templateEntry.UnitPrice,
                Priority = templateEntry.Priority,
                CurrencyId = templateEntry.CurrencyId,

                MatchCriterias = matchCriterias
                    .Select(mc => new ReadModelPI.PassiveInvoiceGetTemplateEntryMatchCriteriaResponse
                    {
                        Id = mc.PassiveInvoiceMatchCriteriaId,
                        Name = mc.Name,
                        Value = mc.Value
                    }).ToList(),

                CheckCriterias = checkCriteriaParameters
                    .GroupBy(cc => cc.PassiveInvoiceCheckCriteriaId)
                    .Select(cc => new ReadModelPI.PassiveInvoiceTemplateEntryCheckCriteriaResponse
                    {
                        CheckCriteriaId = cc.Key,
                        Parameters = cc.Select(ccp => new ReadModelPI.PassiveInvoiceTemplateEntryCheckCriteriaParameterResponse
                        {
                            ParameterId = ccp.PassiveInvoiceCheckCriteriaParameterId,
                            Values = checkCriteriaParameterValues
                                .Where(ccpv => ccpv.PassiveInvoiceCheckCriteriaParameterId == ccp.PassiveInvoiceCheckCriteriaParameterId)
                                .Select(ccpv => ccpv.PassiveInvoiceCheckCriteriaParameterValueId)
                                .ToList()
                        }).ToList()
                    }).ToList(),

                ExclusionIds = deliveryReadModelInterface.PassiveInvoiceGetExclusionsByTemplateEntryId(templateEntry.PassiveInvoiceTemplateEntryId)
                    .Select(ex => ex.PassiveInvoiceReconciliationExclusionId)
                    .ToList(),

                CreatedOnUtc = templateEntry.CreatedOnUtc,
                CreatedByUser = templateEntry.CreatedByUser,
                LastModificationOnUtc = templateEntry.LastModificationOnUtc,
                LastModificationByUser = templateEntry.LastModificationByUser,

                CanEdit = deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanAddOrEdit(templateEntry.PassiveInvoiceTemplateId),
                CanDelete = deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanDelete(templateEntry.PassiveInvoiceTemplateId),
                WillResetInvoicesOnUpdate = deliveryReadModelInterface.PassiveInvoiceTemplateShouldResetInvoices(templateEntry.PassiveInvoiceTemplateId)
            };
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceCreateTemplateEntryResponse> CreateTemplateEntry([FromBody] DTOPI.PassiveInvoiceCreateTemplateEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceCreateTemplateEntryRequest, ReadModelPI.PassiveInvoiceCreateTemplateEntryResponse>(request, new CreateTemplateEntryValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceUpdateTemplateEntryResponse> UpdateTemplateEntry([FromBody] DTOPI.PassiveInvoiceUpdateTemplateEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceUpdateTemplateEntryRequest, ReadModelPI.PassiveInvoiceUpdateTemplateEntryResponse>(request, new UpdateTemplateEntryValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceDeleteTemplateEntryResponse> DeleteTemplateEntry([FromBody] DTOPI.PassiveInvoiceDeleteTemplateEntryRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceDeleteTemplateEntryRequest, ReadModelPI.PassiveInvoiceDeleteTemplateEntryResponse>(request, new DeleteTemplateEntryValidator(this));
        }

        #endregion

        #region INVOICES - Invoice

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetInvoicesResponse> GetInvoices([FromUri] DTOPI.PassiveInvoiceGetInvoicesParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetInvoicesResponse>();

            try
            {
                var validator = new GetInvoicesValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var invoices = deliveryReadModelInterface.PassiveInvoiceGetInvoices(parameters.ProviderId, parameters.TemplateTypeId, parameters.Number, parameters.DateStart, parameters.DateEnd,
                    parameters.TotalNoVatStart, parameters.TotalNoVatEnd, parameters.ExecutionStatusId, parameters.ReconciliationStatusId, parameters.FileNamePdf, parameters.HasExclusions);

                response.Body = new ReadModelPI.PassiveInvoiceGetInvoicesResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = invoices.Count,

                    Rows = invoices.Select(invoice => MapInvoiceFromDb(deliveryReadModelInterface, invoice))
                        .Skip(parameters.PageSize * parameters.CurrentPage)
                        .Take(parameters.PageSize)
                        .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETINVOICES);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceResponse> GetInvoice(int invoiceId)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceResponse>();
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                if (invoiceId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICEIDNOTSPECIFIED);
                }

                var invoice = deliveryReadModelInterface.PassiveInvoiceGetInvoice(invoiceId);
                if (invoice == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_INVOICENOTEXIST);
                }

                response.Body = MapInvoiceFromDb(deliveryReadModelInterface, invoice);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.Body = null;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.Body = null;
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETINVOICE.AddPar(invoiceId));
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        private ReadModelPI.PassiveInvoiceGetInvoiceResponse MapInvoiceFromDb(DELIVERY_ReadModelInterface deliveryReadModelInterface, PassiveInvoiceGetInvoice invoice)
        {
            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(invoice.PassiveInvoiceTemplateId);
            if (template == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
            }

            var execution = default(PassiveInvoiceGetInvoiceExecution);
            if (invoice.LastReconciliationExecutionId.HasValue)
            {
                execution = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecution(invoice.LastReconciliationExecutionId.Value);
                if (execution == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_EXECUTIONNOTEXIST);
                }
            }

            var items = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(invoice.PassiveInvoiceId);

            return new ReadModelPI.PassiveInvoiceGetInvoiceResponse
            {
                Id = invoice.PassiveInvoiceId,
                ProviderId = invoice.PassiveInvoiceProviderId,
                TemplateId = invoice.PassiveInvoiceTemplateId,
                TemplateName = template.Name,

                Number = invoice.Number,
                Date = invoice.Date,
                CurrencyId = invoice.CurrencyId,
                TotalNoVat = invoice.TotalNoVat,
                VatPercentage = invoice.VatPercentage,
                VatValue = invoice.VatValue,
                TotalVat = invoice.TotalVat,
                FileNamePdf = invoice.FileNamePdf,
                FileName = invoice.FileName,

                ItemCount = items.Count,
                ReconciliatedItemCount = items.Count(x => x.ReconciliationStatusId == CommonReadModel.Enums.PassiveInvoiceReconciliationStatus.Reconciliated),
                ExecutionStatusId = execution?.ExecutionStatusId,
                ExecutionStartDate = execution?.StartDate,
                ExecutionEndDate = execution?.EndDate,
                ExecutionExitCode = execution?.ExitCode,

                ReconciliationStatusId = invoice.ReconciliationStatusId,
                ReconciliationErrorCode = invoice.ReconciliationErrorCode,
                ReconciliationErrorDescription = invoice.ReconciliationErrorDescription,

                CanEdit = deliveryReadModelInterface.PassiveInvoiceCanEdit(invoice.PassiveInvoiceId),
                CanDelete = deliveryReadModelInterface.PassiveInvoiceCanDelete(invoice.PassiveInvoiceId),
                HasExclusions = template.HasExclusions
            };
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceCreateInvoiceResponse> CreateInvoice([FromBody] DTOPI.PassiveInvoiceCreateInvoiceRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceCreateInvoiceRequest, ReadModelPI.PassiveInvoiceCreateInvoiceResponse>(request, new CreateInvoiceValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceUpdateInvoiceResponse> UpdateInvoice([FromBody] DTOPI.PassiveInvoiceUpdateInvoiceRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceUpdateInvoiceRequest, ReadModelPI.PassiveInvoiceUpdateInvoiceResponse>(request, new UpdateInvoiceValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceDeleteInvoiceResponse> DeleteInvoice([FromBody] DTOPI.PassiveInvoiceDeleteInvoiceRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceDeleteInvoiceRequest, ReadModelPI.PassiveInvoiceDeleteInvoiceResponse>(request, new DeleteInvoiceValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.PassiveInvoiceValidateInvoiceFileResponse> ValidateInvoiceFile([FromBody] DTOPI.PassiveInvoiceValidateInvoiceFileRequest request)
        {
            return ExecuteWorkflow<DTOPI.PassiveInvoiceValidateInvoiceFileRequest, ReadModelPI.PassiveInvoiceValidateInvoiceFileResponse>(request, new ValidateInvoiceFileValidator(this));
        }

        #endregion

        #region INVOICES - Invoice Item

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceItemsResponse> GetInvoiceItems([FromUri] DTOPI.PassiveInvoiceGetInvoiceItemsParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceItemsResponse>();

            try
            {
                var validator = new GetInvoiceItemsValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var items = deliveryReadModelInterface.PassiveInvoiceGetInvoiceItems(parameters.InvoiceId, parameters.EntryId, parameters.EntryTypeId, parameters.ReconciliationStatusId, parameters.ResourceId, parameters.PeriodStart, parameters.PeriodEnd, parameters.ExclusionId);
                response.Body = new ReadModelPI.PassiveInvoiceGetInvoiceItemsResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = items.Count,

                    Rows = items.Select(item => new ReadModelPI.PassiveInvoiceGetInvoiceItemResponse
                    {
                        Id = item.PassiveInvoiceItemId,

                        TemplateEntryId = item.PassiveInvoiceTemplateEntryId,
                        EntryCode = item.EntryCode,
                        EntryTypeId = item.EntryTypeId,
                        EntryUnitPrice = item.EntryUnitPrice,

                        ReconciliationStatusId = item.ReconciliationStatusId,
                        ReconciliationErrorCode = item.ReconciliationErrorCode,
                        ReconciliationErrorDescription = item.ReconciliationErrorDescription,

                        Code = item.Code,
                        Description = item.Description,
                        ResourceId = item.ResourceId,
                        PeriodStart = item.PeriodStart,
                        PeriodEnd = item.PeriodEnd,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice,
                        ExpectedUnitPrice = item.ExpectedUnitPrice,
                        ExpectedTotalPrice = item.ExpectedTotalPrice,
                        ExclusionIds = item.ExclusionIds
                    }).Skip(parameters.PageSize * parameters.CurrentPage)
                    .Take(parameters.PageSize)
                    .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETINVOICEITEMS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceExecutionsResponse> GetInvoiceExecutions([FromUri] DTOPI.PassiveInvoiceGetInvoiceExecutionsParameters parameters)
        {
            var response = new ApiResponse<ReadModelPI.PassiveInvoiceGetInvoiceExecutionsResponse>();

            try
            {
                var validator = new GetInvoiceExecutionsValidator(this);
                validator.Validate(parameters);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var executions = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecutions(parameters.InvoiceId);
                response.Body = new ReadModelPI.PassiveInvoiceGetInvoiceExecutionsResponse()
                {
                    CurrentPage = parameters.CurrentPage,
                    TotalRows = executions.Count,

                    Rows = executions.Select(execution => new ReadModelPI.PassiveInvoiceGetInvoiceExecutionResponse
                    {
                        Id = execution.PassiveInvoiceReconciliationExecutionId,
                        StatusId = execution.ExecutionStatusId,

                        StartDate = execution.StartDate,
                        EndDate = execution.EndDate,
                        ExitCode = execution.ExitCode,
                        ExitDescription = execution.ExitDescription,

                        CreatedOnUtc = execution.CreatedOnUtc,
                        CreatedByUser = execution.CreatedByUser,
                        CancelledOnUtc = execution.CancelledOnUtc,
                        CancelledByUser = execution.CancelledByUser,
                    }).Skip(parameters.PageSize * parameters.CurrentPage)
                    .Take(parameters.PageSize)
                    .ToList()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETINVOICEEXECUTIONS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.EnqueueInvoiceReconciliationScheduleResponse> EnqueueInvoiceReconciliationSchedule([FromBody] DTOPI.EnqueueInvoiceReconciliationScheduleRequest request)
        {
            return ExecuteWorkflow<DTOPI.EnqueueInvoiceReconciliationScheduleRequest, ReadModelPI.EnqueueInvoiceReconciliationScheduleResponse>(request, new EnqueueInvoiceReconciliationScheduleValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModelPI.CancelInvoiceReconciliationScheduleResponse> CancelInvoiceReconciliationSchedule([FromBody] DTOPI.CancelInvoiceReconciliationScheduleRequest request)
        {
            return ExecuteWorkflow<DTOPI.CancelInvoiceReconciliationScheduleRequest, ReadModelPI.CancelInvoiceReconciliationScheduleResponse>(request, new CancelInvoiceReconciliationScheduleValidator(this));
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.ExportInvoiceItemsResponse> ExportInvoiceItems([FromUri] DTOPI.ExportInvoiceItemsParameters request)
        {
            return ExecuteWorkflow<DTOPI.ExportInvoiceItemsParameters, ReadModelPI.ExportInvoiceItemsResponse>(request, new ExportInvoiceItemsValidator(this));
        }

        [HttpGet]
        public ApiResponse<ReadModelPI.ExportInvoiceDisputeReportResult> ExportInvoiceDisputeReport([FromUri] DTOPI.ExportInvoiceDisputeReportParameters request)
        {
            return ExecuteWorkflow<DTOPI.ExportInvoiceDisputeReportParameters, ReadModelPI.ExportInvoiceDisputeReportResult>(request, new ExportInvoiceDisputeReportValidator(this));
        }

        #endregion

        #region REPORTS - Cost Summary Reports

        [HttpGet]
        public ApiResponse<PassiveInvoiceGetCostSummaryReportsResult> GetCostSummaryReports([FromUri] DTO.PassiveInvoiceGetCostSummaryReportsRequest request)
        {
            var response = new ApiResponse<PassiveInvoiceGetCostSummaryReportsResult>();

            try
            {
                var validator = new GetCostSummaryReportsValidator(this);
                validator.Validate(request);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var costSummaryReports = deliveryReadModelInterface.GetFiberServiceCostSummaryReports(request.CostSummaryReportStatus, request.YearFrom, request.MonthFrom, request.YearTo, request.MonthTo, request.SortBy, request.SortMode, request.CurrentPage, request.PageSize);
                response.Body = costSummaryReports;

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETCOSTSUMMARYREPORTS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<PassiveInvoiceGetCostSummaryReportDetailsResult> GetCostSummaryReportDetails(int costSummaryReportId, bool includeDataCollections = false, DTO.Enums.FiberServiceOrderCustomerType? customerType = null)
        {
            var response = new ApiResponse<PassiveInvoiceGetCostSummaryReportDetailsResult>();

            try
            {
                if (costSummaryReportId <= 0)
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTSNOTSPECIFIED);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var costSummaryReport = deliveryReadModelInterface.GetFiberServiceCostSummaryReport(costSummaryReportId);

                if (costSummaryReport == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTNOTEXIST);

                }

                var invoiceFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFiles(costSummaryReportId);
                var totalProcessableFiles = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileTypesCount();
                var invoiceFileTypes = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileTypes();

                var reportDetails = new PassiveInvoiceGetCostSummaryReportDetailsResult
                {
                    CostSummaryReportId = costSummaryReport.CostSummaryReportId,
                    CostSummaryReportStatus = costSummaryReport.CostSummaryReportStatus,
                    CreatedByUser = costSummaryReport.CreatedByUser,
                    CreatedOnUtc = costSummaryReport.CreatedOnUtc,
                    LastModificationByUser = costSummaryReport.LastModificationByUser,
                    LastModificationOnUtc = costSummaryReport.LastModificationOnUtc,
                    ClosedOnUtc = costSummaryReport.ClosedOnUtc,
                    Month = costSummaryReport.Month,
                    Year = costSummaryReport.Year,
                    CostSummaryReportInvoices = invoiceFiles,
                    TotalProcessableFiles = totalProcessableFiles,
                    FiberServiceCostSummaryReportInvoiceFileTypes = invoiceFileTypes?.ToList() ?? new List<PassiveInvoiceCostSummaryReportInvoiceFileType>()
                };

                List<FiberServiceCostSummaryReportDataCollection> allDataCollections = null;

                if (includeDataCollections && invoiceFiles.Any())
                {
                    var invoiceFileIds = string.Join(",", invoiceFiles.Select(f => f.CostSummaryReportInvoiceFileId));

                    allDataCollections = deliveryReadModelInterface.GetFiberServiceCostSummaryReportDataCollections(invoiceFileIds, customerType: (CommonReadModel.Enums.FiberServiceOrderCustomerType?)customerType);
                }

                foreach (var invoice in invoiceFiles)
                {
                    invoice.Provider = deliveryReadModelInterface
                        .GetFiberServiceCostSummaryReportInvoiceFileType(invoice.FiberServiceCostSummaryReportInvoiceFileTypeId)
                        .Provider;

                    if (includeDataCollections && allDataCollections != null)
                    {
                        invoice.DataCollections = allDataCollections
                            .Where(dc => dc.FiberServiceCostSummaryReportInvoiceFileId == invoice.CostSummaryReportInvoiceFileId)
                            .ToList();
                    }
                }

                response.Body = reportDetails;
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETCOSTSUMMARYREPORT.AddPar(costSummaryReportId));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<PassiveInvoiceCreateCostSummaryReportResult> CreateCostSummaryReport([FromBody] DTO.PassiveInvoiceCreateCostSummaryReportRequest request)
        {
            return ExecuteWorkflow<DTO.PassiveInvoiceCreateCostSummaryReportRequest, ReadModel.PassiveInvoiceCreateCostSummaryReportResult>(request, new CreateCostSummaryReportValidator(this));
        }

        [HttpPost]
        public ApiResponse<PassiveInvoiceDeleteCostSummaryReportResult> DeleteCostSummaryReport([FromBody] DTO.PassiveInvoiceDeleteCostSummaryReportRequest request)
        {
            return ExecuteWorkflow<DTO.PassiveInvoiceDeleteCostSummaryReportRequest, ReadModel.PassiveInvoiceDeleteCostSummaryReportResult>(request, new DeleteCostSummaryReportValidator(this));
        }

        [HttpPost]
        public ApiResponse<PassiveInvoiceConfirmCostSummaryReportResult> ConfirmCostSummaryReport([FromBody] DTO.PassiveInvoiceConfirmCostSummaryReportRequest request)
        {
            return ExecuteWorkflow<DTO.PassiveInvoiceConfirmCostSummaryReportRequest, ReadModel.PassiveInvoiceConfirmCostSummaryReportResult>(request, new ConfirmCostSummaryReportValidator(this));
        }

        [HttpPost]
        public ApiResponse<PassiveInvoiceUploadCostSummaryReportInvoiceFileResult> UploadCostSummaryReportInvoiceFile([FromBody] DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest request)
        {
            return ExecuteWorkflow<DTO.PassiveInvoiceUploadCostSummaryReportInvoiceFileRequest, ReadModel.PassiveInvoiceUploadCostSummaryReportInvoiceFileResult>(request, new UploadCostSummaryReportInvoiceFileValidator(this));
        }

        [HttpPost]
        public ApiResponse<PassiveInvoiceProcessCostSummaryReportResult> ProcessCostSummaryReport([FromBody] DTO.PassiveInvoiceProcessCostSummaryReportRequest request)
        {
            return ExecuteWorkflow<DTO.PassiveInvoiceProcessCostSummaryReportRequest, ReadModel.PassiveInvoiceProcessCostSummaryReportResult>(request, new ProcessCostSummaryReportValidator(this));
        }

        [HttpGet]
        public ApiResponse<PassiveInvoiceCostSummaryReportPreProvisioningKitInvoiceDetailsResult> GetPreProvisioningKitInvoiceDetails(int costSummaryReportId)
        {
            var response = new ApiResponse<PassiveInvoiceCostSummaryReportPreProvisioningKitInvoiceDetailsResult>();
            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var result = new PassiveInvoiceCostSummaryReportPreProvisioningKitInvoiceDetailsResult();

                var costSummaryReport = deliveryReadModelInterface.GetFiberServiceCostSummaryReport(costSummaryReportId);
                if (costSummaryReport == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_COSTSUMMARYREPORTNOTEXIST);
                }

                var template = deliveryReadModelInterface.GetFiberServiceCostSummaryReportInvoiceFileTemplateByTemplateId(FiberServiceCostSummaryReportInvoiceFileTemplateIds.PreProvisioningKit, includeFixedData: true);

                var preprovisioningKitInvoiceFile = deliveryReadModelInterface
                    .GetFiberServiceCostSummaryReportInvoiceFiles(costSummaryReportId)
                    .FirstOrDefault(w => w.FiberServiceCostSummaryReportInvoiceFileTemplateId == FiberServiceCostSummaryReportInvoiceFileTemplateIds.PreProvisioningKit);

                if (preprovisioningKitInvoiceFile != null && template != null)
                {
                    var dataCollections = deliveryReadModelInterface.GetFiberServiceCostSummaryReportDataCollections(preprovisioningKitInvoiceFile.CostSummaryReportInvoiceFileId.ToString());
                    var aggregatedItems = AggregateFixedTemplateItems(template, dataCollections);

                    result.Items = aggregatedItems;

                    result.ReferenceDate = new DateTime(costSummaryReport.Year, costSummaryReport.Month, 1);
                }

                response.Body = result;
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_GETCOSTSUMMARYREPORT.AddPar(costSummaryReportId));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        private List<PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem> AggregateFixedTemplateItems(FiberServiceCostSummaryReportInvoiceFileTemplate template, List<FiberServiceCostSummaryReportDataCollection> dataCollections)
        {
            var items = new List<PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem>();

            if (template?.FixedItems == null)
            {
                return items;
            }

            var orderedFixedItems = template.FixedItems
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId)
                .ToList();

            foreach (var fixedItem in orderedFixedItems)
            {
                var matchingCollections = (dataCollections ?? new List<FiberServiceCostSummaryReportDataCollection>())
                    .Where(dc => string.Equals(dc.ItemDescription, fixedItem.Name, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var item = new PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem
                {
                    Name = fixedItem.Name,
                    DisplayName = fixedItem.DisplayName,
                    UnitAmount = fixedItem.UnitAmount,
                    ArubaAmount = 0,
                    SeflowAmount = 0,
                    EmployeeAmount = 0,
                    UnknownAmount = 0,
                    ArubaUnits = 0,
                    SeflowUnits = 0,
                    EmployeeUnits = 0,
                    UnknownUnits = 0
                };

                foreach (var dc in matchingCollections)
                {
                    switch (dc.CustomerType)
                    {
                        case ReadModel.Enums.FiberServiceOrderCustomerType.Customer:
                        case ReadModel.Enums.FiberServiceOrderCustomerType.FondazioneUgoBordoni:
                            item.ArubaAmount += dc.Amount;
                            item.ArubaUnits++;
                            break;

                        case ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra:
                            item.SeflowAmount += dc.Amount;
                            item.SeflowUnits++;
                            break;

                        case ReadModel.Enums.FiberServiceOrderCustomerType.Employee:
                            item.EmployeeAmount += dc.Amount;
                            item.EmployeeUnits++;
                            break;

                        default:
                            item.UnknownAmount += dc.Amount;
                            item.UnknownUnits++;
                            break;
                    }
                }

                items.Add(item);
            }

            return items;
        }
        #endregion
    }
}
