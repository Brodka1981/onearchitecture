using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly3;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3
{
    internal static class DocFly3Mapper
    {

        #region Requests (Docfly2 -> DocFly3)

        /// <summary>
        /// Mappatura da /private/creaAzienda di DocFly2 a /base/user/create di DocFly3, prima chiamata di creazione utenza su DocFly3
        /// </summary>
        public static BaseUserCreateRequest ToBaseUserCreateDF3(this CreateUserRequest req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req));
            }
            var respDF3 = new BaseUserCreateRequest
            {
                owner = new Owner
                {
                    username = req.username,
                    email = req.email,
                    pec = req.pec,                    
                    address = req.indirizzo,
                    city = req.comune,
                    district = req.provincia,
                    country = req.stato,
                    cap = req.cap,
                    type = req.tipoTitolare.ToDF3UserType(),
                }
            };

            resolveInfoForUserType(respDF3, req);

            return respDF3;
        }

        /// <summary>
        /// Mappatura da /private/creaAzienda di DocFly2 a /base/service/contractdata di DocFly3, seconda chiamata di creazione utenza su DocFly3
        /// </summary>
        public static BaseServiceContractdataRequest ToBaseServiceContractDataDF3(this CreateUserRequest req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req));
            }
            DateTime? expiryDate = null;
            if (req.dataScadenza.HasValue)
            {
                expiryDate = new DateTime(req.dataScadenza.Value.Ticks, DateTimeKind.Utc);
            }
            return new BaseServiceContractdataRequest()
            {
                user = new Entities.User()
                {
                    username = req.username,
                },
                service = new ServiceRequest()
                {
                    expiryDate = expiryDate,
                    quota = req.numGb,
                    users = req.numUtenti,
                    autoUpgradeQuota = 0,
                    reseller = new Reseller()
                    {
                        code = req.resellerCode,
                        peo = req.email,
                        pec = req.pec,
                        channel = "CARRELLO",
                    },
                    docclasses = req.numClassi,
                },
            };
        }

        /// <summary>
        /// Mappatura da /private/creaAzienda di DocFly2 a /base/service/archives di DocFly3, terza chiamata di creazione utenza su DocFly3
        /// </summary>
        public static BaseServiceArchivesRequest ToBaseServiceArchivesDF3(this CreateUserRequest req, string serviceId)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req));
            }

            if (string.IsNullOrWhiteSpace(serviceId))
            {
                throw new ArgumentException($"{nameof(serviceId)} missing or empty", nameof(serviceId));
            }

            return new BaseServiceArchivesRequest()
            {
                serviceId = serviceId,
                archives = new ArchiveRequest[] {
                    new ArchiveRequest() {
                        vatNumber   = req.partitaiva,
                        country = req.stato,
                    }
                }
            };
        }

        /// <summary>
        /// Mappatura da /private/infoAzienda di DocFly2 a /base/user/details di DocFly3
        /// </summary>
        public static BaseUserDetailsRequest ToBaseUserDetailsRequestDF3(this GetInfoAziendaRequest req)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req));
            }

            return new BaseUserDetailsRequest
            {
                user = new Entities.User
                {
                    username = req.username
                },
                showExpiredServices = false
            }; ;
        }

        /// <summary>
        /// Mappatura da /private/aggiornaAzienda di DocFly2 a /base/users/update di DocFly3
        /// </summary>
        public static BaseUsersUpdateRequest ToBaseUsersUpdateRequestDF3(this DocFlyAllineaAnagraficaRequest req, string userId)
        {
            return new BaseUsersUpdateRequest
            {
                userId = userId,
                owner = new Owner
                {
                    username = req.username,
                    name = req.Nome,
                    businessName = req.RagioneSociale,
                    email = req.Email,
                    pec = req.Pec,
                    phone = req.Telefono,
                    vatNumber = req.CodiceFiscale,
                    address = req.Indirizzo,
                    cap = req.Cap,
                    city = req.Comune,
                    district = req.Provincia,
                    country = req.Stato
                },
                preservationResp = new Responsible
                {
                    name = req.RespConsNome,
                    taxCode = req.RespConsCodiceFiscale,
                    surname = req.RespConsCognome
                },
                producerResp = new Responsible
                {
                    name = req.RespProdNome,
                    surname = req.RespProdCognome,
                    taxCode = req.RespProdCodiceFiscale,
                    email = req.RespProdEmail,
                    pec = req.RespProdPec
                }
            };
        }

        /// <summary>
        /// Mappatura da /updateStatoServizio di DocFly2 a /base/user/[suspend/resume/deactivate] di DocFly3
        /// </summary>
        public static BaseUserStatusChangeRequest ToBaseUserStatusChangeRequestDF3(this StatusRequest req, int userId)
        {
            if (req == null)
            {
                throw new ArgumentNullException(nameof(req));
            }

            return new BaseUserStatusChangeRequest()
            {
                userId = $"{userId}"
            };
        }

        /// <summary>
        /// Mappatura da /updateDataServizio di DocFly2 a /base/users/update di DocFly3
        /// </summary>
        public static BaseUsersUpdateRequest ToBaseUsersUpdateRequestDF3(this ExpirationDateRequest req, string userId)
        {
            return new BaseUsersUpdateRequest()
            {
                userId = userId,
                service = new ServiceRequest()
                {
                    expiryDate = new DateTime(req.ExpirationDateUtc.Ticks, DateTimeKind.Utc)
                }
            };
        }

        /// <summary>
        /// Mappatura da /updateQuotaProduttore di DocFly2 a /base/users/update di DocFly3
        /// </summary>
        public static BaseUsersUpdateRequest ToBaseUsersUpdateRequestDF3(string userId, int? newQuota)
        {
            return new BaseUsersUpdateRequest()
            {
                userId = userId,
                service = new ServiceRequest()
                {                   
                    quota = newQuota
                }
            };
        }

        /// <summary>
        /// Mappatura da /getQuotaProduttore di DocFly2 a /base/user/details di DocFly3
        /// </summary>
        public static BaseUserArchivesRequest ToBaseUserArchivesRequestDF3(this UsernameRequest req)
        {
            return new BaseUserArchivesRequest()
            {
                user = new Entities.User
                {
                    username = req.Username,
                }
            };
        }

        #endregion

        #region Responses (DocFly3 -> DocFly2)

        /// <summary>
        /// Traduce lo stato utente utilizzato da DocFly3 
        /// </summary>
        private static int ToUserStatusDF2(this string userStatus)
        {
           
            if(userStatus.Equals(UserStatus.ACTIVE.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.ACTIVE;
            if (userStatus.Equals(UserStatus.INACTIVE.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.INACTIVE;
            if (userStatus.Equals(UserStatus.LOCKED.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.LOCKED;
            if (userStatus.Equals(UserStatus.LOCKED_SUSPENDED.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.LOCKED_SUSPENDED;
            if (userStatus.Equals(UserStatus.SUSPENDED.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.SUSPENDED;
            if (userStatus.Equals(UserStatus.UNUSED.ToString(), StringComparison.InvariantCultureIgnoreCase))
                return (int)UserStatus.UNUSED;
            
            throw new ArgumentException($"Invalid user status '{userStatus}'", nameof(userStatus));
            
        }

        /// <summary>
        /// Mappatura da /base/user/details di DocFly3 a /private/infoAzienda di DocFly2
        /// </summary>
        public static GetInfoAziendaResponse ToGetInfoAziendaResponseDF2(this DocFly3Response<BaseUserDetailsData> resp)
        {
            GetInfoAziendaResponse response = new GetInfoAziendaResponse();
            var respData = resp.data;

            if (resp.data != null)
            {
                GetInfoAziendaResponseDetail detail = new GetInfoAziendaResponseDetail
                {
                    username = respData.owner.username,
                    codiceFiscale = respData.owner.businessTaxCode,
                    ragioneSociale = respData.owner.businessName,
                    partitaiva = respData.owner.vatNumber,
                    pec = respData.owner.pec,
                    email = respData.owner.email,
                    respConsCodiceFiscale = respData.producerResp.taxCode,
                    respConsNome = respData.producerResp.name,
                    respConsCognome = respData.producerResp.surname,
                    respConsTelefono = respData.owner.phone,
                    respProdNome = respData.preservationResp.name,
                    respProdCognome = respData.preservationResp.surname,
                    respProdCodiceFiscale = respData.preservationResp.taxCode,
                    respProdEmail = respData.preservationResp.email,
                    respProdPec = respData.preservationResp.pec,
                    respProdTelefono = respData.owner.phone,
                    numUtenti = respData.service.users ?? 0,
                    numArchivi = respData.service.totalArchiveNumber ?? 0,
                    numClassi = respData.service.quota ?? 0,
                    dataScadenza = (respData.service.expiryDate?.ToString()),
                    indirizzo = respData.owner.address,
                    cap = respData.owner.cap,
                    comune = respData.owner.city,
                    provincia = respData.owner.district,
                    stato = respData.owner.country,
                    numUtentiAllocati = respData.service.usedUsers ?? 0,
                    numArchiviAllocati = respData.service.usedArchives ?? 0,
                    numGbAllocatiInByte = respData.service.usedQuota ?? 0,
                    statoUtente = respData.owner.userStatus.ToUserStatusDF2(),
                };
                response.data = detail;
            }

            if (resp.errors.Length > 0)
            {
                string errorMsg = "";
                for (int i = 0; i < resp.errors.Length; i++)
                {
                    var error = resp.errors[i];
                    errorMsg += $"{error.code} : {error.detailedMessage};";
                }
                response.ErrorMessage = errorMsg;
                response.Success = false;
            }
            else
            {
                response.Success = true;
            }

            return response;
        }

        /// <summary>
        /// Mappatura da /base/user/archives di DocFly3 a /getQuotaProduttore di DocFly2
        /// </summary>
        public static DocFlyResponseResult<QuotaResponse> ToGetQuotaResponseDF2(this DocFly3Response<BaseUserArchivesData> resp, DocFly3Response<BaseUserDetailsData>  userDetails)
        {
            // Nell'elemento data.content della risposta c'è la lista di archivi per l'utente
            // In userDetails c'è il totale dello spazio per l'utente

            if (resp?.data?.content != null && userDetails?.data?.service != null)
            {
                var data = resp.data.content;

                return new DocFlyResponseResult<QuotaResponse>
                {
                    Success = true,
                    ErrorMessage = string.Empty,
                    Data = new QuotaResponse()
                    {
                        Result = "OK",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                        UsedUserSpace = userDetails.data.service.usedQuota ?? 0,
                        TotalUserSpace = userDetails.data.service.quota ?? 0,
                        ErrorType = 0,
                        Error = "",
                        ArchiveList = data.Select(arc => new ArchiveList()
                        {
                            Name = arc.archiveId,
                            Type = arc.archiveType,
                            NodeRef = "",
                            UsedSpace = arc.usedQuota ?? 0
                        }).ToList()
                    }
                };
            }
            else
            {
                StringBuilder errorMsg = new StringBuilder();
                if (resp.errors.Length > 0)
                {
                    for (int i = 0; i < resp.errors.Length; i++)
                    {
                        var error = resp.errors[i];
                        errorMsg.AppendLine($"{error.code}: {error.detailedMessage};");
                    }
                }

                if(resp == null || resp.data == null || resp.data.content == null)
                    errorMsg.AppendLine($"No archives details provided");

                if (userDetails == null || userDetails.data == null || userDetails.data.service == null)
                    errorMsg.AppendLine($"No user details provided");

                return new DocFlyResponseResult<QuotaResponse>
                {
                    Success = false,
                    ErrorMessage = errorMsg.ToString(),
                    Data = new QuotaResponse()
                    {
                        Result = "KO",
                        Error = errorMsg.ToString(),
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    }
                };
            }
        }

        /// <summary>
        /// Mappatura da /base/user/[suspend/resume/deactivate] di DocFly3 a /updateStatoServizio di DocFly2
        /// </summary>
        public static DocFlyResponseResult<GenericResponse> ToGenericResponseDF2(this DocFly3ResponseArray<BaseUserStatusChangeData> resp)
        {
            if (resp.data != null)
            {
                return new DocFlyResponseResult<GenericResponse>()
                {
                    Success = true,
                    ErrorMessage = string.Empty,
                    Data = new GenericResponse()
                    {
                        Result = "OK",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    },
                };
            }
            else
            {
                return new DocFlyResponseResult<GenericResponse>()
                {
                    Success = false,
                    ErrorMessage = string.Join<Error>(", ", resp.errors),
                    Data = new GenericResponse()
                    {
                        Result = "KO",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    },
                };
            }
        }

        /// <summary>
        /// Mappatura da /base/service/archives di DocFly3 a /private/creaAzienda di DocFly2
        /// </summary>
        public static CreateUserResponse ToCreateUserResponseDF2(this DocFly3Response<BaseServiceArchivesData> resp, CreateUserRequest req)
        {
            CreateUserResponse response = new CreateUserResponse
            {
                data = new NewUserData
                {
                    ragioneSociale = req.ragioneSociale,
                    pec = req.ragioneSociale,
                    indirizzo = req.indirizzo,
                    cap = req.cap,
                    comune = req.comune,
                    stato = req.stato,
                    resellerCode = req.resellerCode,
                    riferimentoEsterno = req.riferimentoEsterno,
                    codiceFiscale = req.codiceFiscale,
                    partitaiva = req.partitaiva,
                    numUtenti = req.numUtenti,
                    numArchivi = req.numArchivi,
                    numClassi = req.numClassi,
                    numGb = req.numGb,
                    dataScadenza = req.dataScadenza.ToString(),
                    username = req.username
                },
                Success = true
            };
            if (resp.errors.Length > 0)
            {
                StringBuilder errorMsg = new StringBuilder();
                for (int i = 0; i < resp.errors.Length; i++)
                {
                    var error = resp.errors[i];
                    errorMsg.Append($"{error.code} : {error.detailedMessage};");
                }
                response.ErrorMessage = errorMsg.ToString();
                response.Success = false;
            }

            return response;
        }

        /// <summary>
        /// Mappatura da condizione di errore in /base/service/archives di DocFly3 a /private/creaAzienda di DocFly2
        /// </summary>
        public static CreateUserResponse ToCreateUserResponseDF2(this Exception exc, CreateUserRequest req)
        {
            return new CreateUserResponse
            {
                data = new NewUserData
                {
                    ragioneSociale = req.ragioneSociale,
                    pec = req.ragioneSociale,
                    indirizzo = req.indirizzo,
                    cap = req.cap,
                    comune = req.comune,
                    stato = req.stato,
                    resellerCode = req.resellerCode,
                    riferimentoEsterno = req.riferimentoEsterno,
                    codiceFiscale = req.codiceFiscale,
                    partitaiva = req.partitaiva,
                    numUtenti = req.numUtenti,
                    numArchivi = req.numArchivi,
                    numClassi = req.numClassi,
                    numGb = req.numGb,
                    dataScadenza = req.dataScadenza.ToString(),
                    username = req.username
                },
                Success = false,
                ErrorMessage = exc.Message,
            };
        }

        /// <summary>
        /// Mappatura da /base/user/details di DocFly3 a /private/aggiornaAzienda di DocFly2
        /// </summary>
        public static CreateUserResponse ToUpdateDataResponseDF2(this DocFly3Response<BaseUsersUpdateData> resp)
        {
            CreateUserResponse createUserResponse = new CreateUserResponse();
            if (resp.data != null)
            {
                var owner = resp.data.owner;
                var service = resp.data.service;
                var preservationResp = resp.data.producerResp;
                var producerResp = resp.data.producerResp;

                NewUserData newUserData = new NewUserData
                {
                    ragioneSociale = owner.businessName,
                    pec = owner.pec,
                    indirizzo = owner.address,
                    cap = owner.cap,
                    comune = owner.city,
                    stato = owner.country,
                    codiceFiscale = owner.taxCode,
                    partitaiva = owner.businessTaxCode,
                    numArchivi = service?.totalArchiveNumber ?? 0,
                    numClassi = service?.quota ?? 0,
                    dataScadenza = service?.expiryDate.ToString(),
                    username = owner.username,
                    numArchiviAllocati = service?.usedArchives ?? 0,
                    numUtenti = service?.users ?? 0,
                    numUtentiAllocati = service?.usedUsers ?? 0,
                    //numClassiAllocate = service?.usedQuota ?? 0,
                };

                createUserResponse.data = newUserData;
                createUserResponse.status = "OK";
                createUserResponse.Success = true;
            }
            if (resp.errors.Length > 0)
            {
                string errorMsg = "";
                for (int i = 0; i < resp.errors.Length; i++)
                {
                    var error = resp.errors[i];
                    errorMsg += $"{error.code} : {error.detailedMessage};";
                }
                createUserResponse.Success = false;
                createUserResponse.status = "KO";
                createUserResponse.ErrorMessage = errorMsg;
            }

            return createUserResponse;
        }

        /// <summary>
        /// Mappatura da /base/users/update di DocFly3 a /updateDataServizio di DocFly2
        /// </summary>
        public static DocFlyResponseResult<GenericResponse> ToSetExpirationDateResponseDF2(this DocFly3Response<BaseUserDetailsData> resp)
        {
            if (resp.data != null)
            {
                return new DocFlyResponseResult<GenericResponse>()
                {
                    Success = true,
                    ErrorMessage = string.Empty,
                    Data = new GenericResponse()
                    {
                        Result = "OK",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    },
                };
            }
            else
            {
                return new DocFlyResponseResult<GenericResponse>()
                {
                    Success = false,
                    ErrorMessage = string.Join<Error>(", ", resp.errors),
                    Data = new GenericResponse()
                    {
                        Result = "KO",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    },
                };
            }
        }

        /// <summary>
        /// Mappatura da /base/users/update di DocFly3 a /updateQuotaProduttore di DocFly2
        /// </summary>
        public static DocFlyResponseResult<SetQuotaResponse> ToSetQuotaResponseDF2(this DocFly3Response<BaseUserDetailsData> resp)
        {
            if (resp.data != null)
            {
                return new DocFlyResponseResult<SetQuotaResponse>()
                {
                    Success = true,
                    ErrorMessage = string.Empty,
                    Data = new SetQuotaResponse()
                    {
                        Result = "OK",
                        UserSpace = resp.data.service.quota ?? 0,
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    },
                };
            }
            else
            {
                return new DocFlyResponseResult<SetQuotaResponse>()
                {
                    Success = false,
                    ErrorMessage = string.Join<Error>(", ", resp.errors),
                    Data = new SetQuotaResponse()
                    {
                        Result = "KO",
                        Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    },
                };
            }



        }

        #endregion

        #region Private

        /// <summary>
        /// Valorizza i campi surname, businessName, taxCode, businessTaxCode e vatNumber in base al tipo utente in creazione
        /// </summary>
        private static void resolveInfoForUserType(BaseUserCreateRequest req, CreateUserRequest crReq)
        {
            switch (req.owner.type)
            {
                case DocFly3UserType.PRIVATE_PERSON:
                    // Persona fisica: cognome da ragioneSociale su surname e codice fiscale (su taxCode)
                    req.owner.taxCode = crReq.codiceFiscale;
                    req.owner.surname = crReq.ragioneSociale;
                    break;

                case DocFly3UserType.PA:
                case DocFly3UserType.COMPANY:
                    // Pubblica amministrazione e azienda: ragione sociale, codice fiscale (su businessTaxCode) e partita IVA
                    req.owner.businessTaxCode = crReq.codiceFiscale;
                    req.owner.vatNumber = crReq.partitaiva;
                    req.owner.businessName = crReq.ragioneSociale;
                    break;

                case DocFly3UserType.FREELANCE:
                    // Libero professionista: cognome da ragioneSociale su surname, codice fiscale (su taxCode) e partita IVA
                    req.owner.taxCode = crReq.codiceFiscale;
                    req.owner.vatNumber = crReq.partitaiva;
                    req.owner.surname = crReq.ragioneSociale;
                    break;

                case DocFly3UserType.INDIVIDUAL_COMPANY:
                    // Ditta individuale: ragione sociale, codice fiscale (su taxCode) e partita IVA
                    req.owner.taxCode = crReq.codiceFiscale;
                    req.owner.vatNumber = crReq.partitaiva;
                    req.owner.businessName = crReq.ragioneSociale;
                    break;

                default:
                    throw new ArgumentException($"Invalid user type '{req.owner.type}' in request", nameof(req.owner.type));
            }
        }

        /// <summary>
        /// Traduce il tipo utente utilizzato in technorail nel tipo utente utilizzato in DocFly3
        /// </summary>
        private static DocFly3UserType ToDF3UserType(this int userType)
        {
            switch (userType)
            {
                case (int)SubjectLegalType.Individual:
                    return DocFly3UserType.PRIVATE_PERSON;

                case (int)SubjectLegalType.Freelance:
                    return DocFly3UserType.FREELANCE;

                case (int)SubjectLegalType.Company_Business:
                    return DocFly3UserType.COMPANY;

                case (int)SubjectLegalType.IndividualBusiness:
                    return DocFly3UserType.INDIVIDUAL_COMPANY;

                case 5:
                    // Possibile forzatura su OPProcessSubConservationOrders (dato letto da Invoicing)
                    return DocFly3UserType.PA;

                default:
                    throw new ArgumentException($"Invalid user type '{userType}'", nameof(userType));
            }
        }



        #endregion
    }
}
