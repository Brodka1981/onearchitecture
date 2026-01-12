using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Runtime.Caching;
using System.Xml.Linq;
using DTO = Aruba.Business.DTO;


namespace Aruba.Interfaces.ReadModel
{
    public class TECHNO_CUST_ReadModelInterface : ModelInterfaceBase
    {

        readonly ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        public TECHNO_CUST_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public List<int> GetCustomerIdsByEmail(string email)
        {
            return dal
                .ArubaTechnorailContext
                .GetCustomerIdsByEmail(email)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();
        }

        public int? GetLoginFromAnagrafica(string contextUserName)
        {

            var result = dal.ArubaTechnorailContext.USP_GetLoginFromAnagrafica(contextUserName).ToList();
            if (result != null && result.Any())
            {
                return result.FirstOrDefault().Value;
            }
            else
            {
                return null;
            }
        }

        public GetAnagraficaByLoginIdResult GetAnagraficaByLoginId(int loginId)
        {
            var dbResult = dal.ArubaTechnorailContext.USP_Anagrafica_GetCustomerDetail(loginId).Select(x =>
                new GetAnagraficaByLoginIdResult()
                {
                    IDAnagrafica = x.IDAnagrafica,
                    FirstName = x.FirstName,
                    BusinessName = x.BussinesName,
                    FiscalCodeVat = !string.IsNullOrWhiteSpace(x.VatNumber) ? x.VatNumber : x.FiscalCode,
                    Address = x.Address,
                    City = x.Commune,
                    ZipCode = x.ZipCode,
                    ProvinceCode = x.ProvinceCode,
                    StateCode = x.StateCode,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    IDTipoUtenteAnagrafica = x.CustomerTypeId,
                    CommLanguage = x.CommLanguage
                }).FirstOrDefault();

            return dbResult;
        }

        public int? GetAnagrficaIDByLogin(string login)
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLogin(login).SingleOrDefault();
        }

        public int? GetAnagraficaIDByNomeDominio(string nomedominio)
        {
            return dal.ArubaTechnorailContext.USP_UserDomini_GetIDAnagraficaByNomeDominio(nomedominio).SingleOrDefault();
        }
        public int? GetAnagraficaIDByNomeDominioEx(string nomedominio)
        {

            return dal.ArubaTechnorailContext.USP_UserDomini_GetIDAnagraficaByNomeDominioEx(nomedominio).SingleOrDefault();
        }

        public Anagrafica GetAnagraficaByPIVA(string VATCode)
        {
            #region ObjectParameter used in sp Call
            ObjectParameter iDAnagrafica = new ObjectParameter("iDAnagrafica", typeof(int));
            ObjectParameter codiceAnagrafico = new ObjectParameter("codiceAnagrafico", typeof(int));
            ObjectParameter codCliente = new ObjectParameter("codCliente", typeof(decimal));
            ObjectParameter password = new ObjectParameter("password", typeof(string));
            ObjectParameter codClienteDominiAruba = new ObjectParameter("codClienteDominiAruba", typeof(string));
            ObjectParameter passwordDominiAruba = new ObjectParameter("passwordDominiAruba", typeof(string));
            ObjectParameter nome = new ObjectParameter("nome", typeof(string));
            ObjectParameter cognomeRs = new ObjectParameter("cognomeRs", typeof(string));
            ObjectParameter codFisPi = new ObjectParameter("codFisPi", typeof(string));
            ObjectParameter indirizzo = new ObjectParameter("indirizzo", typeof(string));
            ObjectParameter comune = new ObjectParameter("comune", typeof(string));
            ObjectParameter cap = new ObjectParameter("cap", typeof(string));
            ObjectParameter pr = new ObjectParameter("pr", typeof(string));
            ObjectParameter stato = new ObjectParameter("stato", typeof(string));
            ObjectParameter cell = new ObjectParameter("cell", typeof(string));
            ObjectParameter tel = new ObjectParameter("tel", typeof(string));
            ObjectParameter fax = new ObjectParameter("fax", typeof(string));
            ObjectParameter email = new ObjectParameter("email", typeof(string));
            ObjectParameter realm = new ObjectParameter("realm", typeof(string));
            ObjectParameter note = new ObjectParameter("note", typeof(string));
            ObjectParameter codicePasspartout = new ObjectParameter("codicePasspartout", typeof(string));
            ObjectParameter flagRivenditore = new ObjectParameter("flagRivenditore", typeof(int));
            ObjectParameter importato = new ObjectParameter("importato", typeof(decimal));
            ObjectParameter codiceFiscale = new ObjectParameter("codiceFiscale", typeof(string));
            ObjectParameter partitaIva = new ObjectParameter("partitaIva", typeof(string));
            ObjectParameter flagAzPr = new ObjectParameter("flagAzPr", typeof(int));
            ObjectParameter userName = new ObjectParameter("userName", typeof(string));
            ObjectParameter userPass = new ObjectParameter("userPass", typeof(string));
            ObjectParameter abi = new ObjectParameter("abi", typeof(string));
            ObjectParameter cab = new ObjectParameter("cab", typeof(string));
            ObjectParameter contoCorrente = new ObjectParameter("contoCorrente", typeof(string));
            ObjectParameter nomeBanca = new ObjectParameter("nomeBanca", typeof(string));
            ObjectParameter tipoDocumento = new ObjectParameter("tipoDocumento", typeof(string));
            ObjectParameter numeroDocumento = new ObjectParameter("numeroDocumento", typeof(string));
            ObjectParameter iDTipoUtenteAnagrafica = new ObjectParameter("iDTipoUtenteAnagrafica", typeof(int));
            #endregion

            dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIVA(VATCode, iDAnagrafica, codiceAnagrafico, codCliente,
                password, codClienteDominiAruba, passwordDominiAruba, nome, cognomeRs, codFisPi, indirizzo, comune, cap, pr, stato, cell, tel,
                fax, email, realm, note, codicePasspartout, flagRivenditore, importato, codiceFiscale, partitaIva, flagAzPr, userName,
                userPass, abi, cab, contoCorrente, nomeBanca, tipoDocumento, numeroDocumento, iDTipoUtenteAnagrafica);

            if (iDAnagrafica.Value != null && iDAnagrafica.Value.ToIntNull() == null)
                return null;

            return new Anagrafica
            {
                #region setting property values
                IDAnagrafica = (int)iDAnagrafica.Value,
                CodiceAnagrafico = codiceAnagrafico.Value.ToIntNull(),
                CodCliente = codCliente.Value.ToIntNull(),
                Password = password.Value.ToString(),
                CodClienteDominiAruba = password.Value.ToString(),
                PasswordDominiAruba = password.Value.ToString(),
                Nome = nome.Value.ToString(),
                CognomeRs = cognomeRs.Value.ToString(),
                CodFisPi = codFisPi.Value.ToString(),
                Indirizzo = indirizzo.Value.ToString(),
                Comune = comune.Value.ToString(),
                Cap = cap.Value.ToString(),
                Provincia = pr.Value.ToString(),
                Stato = stato.Value.ToString(),
                Cell = cell.Value.ToString(),
                Telefono = tel.Value.ToString(),
                Fax = fax.Value.ToString(),
                Email = email.Value.ToString(),
                Realm = realm.Value.ToString(),
                Note = note.Value.ToString(),
                CodicePasspartout = codicePasspartout.Value.ToString(),
                FlagRivenditore = flagRivenditore.Value.ToIntNull(),
                Importato = importato.Value.ToIntNull(),
                CodiceFiscale = codiceFiscale.Value.ToString(),
                PartitaIva = partitaIva.Value.ToString(),
                FlagAzPr = flagAzPr.Value.ToBoolNull(),
                UserName = userName.Value.ToString(),
                UserPass = userPass.Value.ToString(),
                Abi = abi.Value.ToString(),
                Cab = cab.Value.ToString(),
                ContoCorrente = contoCorrente.Value.ToString(),
                NomeBanca = nomeBanca.Value.ToString(),
                TipoDocumento = tipoDocumento.Value.ToString(),
                NumeroDocumento = numeroDocumento.Value.ToString(),
                IDTipoUtenteAnagrafica = iDTipoUtenteAnagrafica.Value.ToIntNull()
                #endregion
            };

        }

        public Anagrafica GetAnagraficaByCodiceFiscale(string TaxCode)
        {
            #region objectParametr using in SP call
            ObjectParameter iDAnagrafica = new ObjectParameter("iDAnagrafica", typeof(int));
            ObjectParameter codiceAnagrafico = new ObjectParameter("codiceAnagrafico", typeof(int));
            ObjectParameter codCliente = new ObjectParameter("codCliente", typeof(decimal));
            ObjectParameter password = new ObjectParameter("password", typeof(string));
            ObjectParameter codClienteDominiAruba = new ObjectParameter("codClienteDominiAruba", typeof(string));
            ObjectParameter passwordDominiAruba = new ObjectParameter("passwordDominiAruba", typeof(string));
            ObjectParameter nome = new ObjectParameter("nome", typeof(string));
            ObjectParameter cognomeRs = new ObjectParameter("cognomeRs", typeof(string));
            ObjectParameter codFisPi = new ObjectParameter("codFisPi", typeof(string));
            ObjectParameter indirizzo = new ObjectParameter("indirizzo", typeof(string));
            ObjectParameter comune = new ObjectParameter("comune", typeof(string));
            ObjectParameter cap = new ObjectParameter("cap", typeof(string));
            ObjectParameter pr = new ObjectParameter("pr", typeof(string));
            ObjectParameter stato = new ObjectParameter("stato", typeof(string));
            ObjectParameter cell = new ObjectParameter("cell", typeof(string));
            ObjectParameter tel = new ObjectParameter("tel", typeof(string));
            ObjectParameter fax = new ObjectParameter("fax", typeof(string));
            ObjectParameter email = new ObjectParameter("email", typeof(string));
            ObjectParameter realm = new ObjectParameter("realm", typeof(string));
            ObjectParameter note = new ObjectParameter("note", typeof(string));
            ObjectParameter codicePasspartout = new ObjectParameter("codicePasspartout", typeof(string));
            ObjectParameter flagRivenditore = new ObjectParameter("flagRivenditore", typeof(int));
            ObjectParameter importato = new ObjectParameter("importato", typeof(decimal));
            ObjectParameter codiceFiscale = new ObjectParameter("codiceFiscale", typeof(string));
            ObjectParameter partitaIva = new ObjectParameter("partitaIva", typeof(string));
            ObjectParameter flagAzPr = new ObjectParameter("flagAzPr", typeof(bool));
            ObjectParameter userName = new ObjectParameter("userName", typeof(string));
            ObjectParameter userPass = new ObjectParameter("userPass", typeof(string));
            ObjectParameter abi = new ObjectParameter("abi", typeof(string));
            ObjectParameter cab = new ObjectParameter("cab", typeof(string));
            ObjectParameter contoCorrente = new ObjectParameter("contoCorrente", typeof(string));
            ObjectParameter nomeBanca = new ObjectParameter("nomeBanca", typeof(string));
            ObjectParameter tipoDocumento = new ObjectParameter("tipoDocumento", typeof(string));
            ObjectParameter numeroDocumento = new ObjectParameter("numeroDocumento", typeof(string));
            ObjectParameter iDTipoUtenteAnagrafica = new ObjectParameter("iDTipoUtenteAnagrafica", typeof(int));
            #endregion

            dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByCodiceFiscale(TaxCode, iDAnagrafica, codiceAnagrafico, codCliente,
                password, codClienteDominiAruba, passwordDominiAruba, nome, cognomeRs, codFisPi, indirizzo, comune, cap, pr, stato, cell, tel,
                fax, email, realm, note, codicePasspartout, flagRivenditore, importato, codiceFiscale, partitaIva, flagAzPr, userName,
                userPass, abi, cab, contoCorrente, nomeBanca, tipoDocumento, numeroDocumento, iDTipoUtenteAnagrafica);

            if (iDAnagrafica.Value != null && iDAnagrafica.Value.ToIntNull() == null)
                return null;

            return new Anagrafica()
            {
                #region setting property values
                IDAnagrafica = (int)iDAnagrafica.Value,
                CodiceAnagrafico = codiceAnagrafico.Value.ToIntNull(),
                CodCliente = codCliente.Value.ToIntNull(),
                Password = password.Value.ToString(),
                CodClienteDominiAruba = password.Value.ToString(),
                PasswordDominiAruba = password.Value.ToString(),
                Nome = nome.Value.ToString(),
                CognomeRs = cognomeRs.Value.ToString(),
                CodFisPi = codFisPi.Value.ToString(),
                Indirizzo = indirizzo.Value.ToString(),
                Comune = comune.Value.ToString(),
                Cap = cap.Value.ToString(),
                Provincia = pr.Value.ToString(),
                Stato = stato.Value.ToString(),
                Cell = cell.Value.ToString(),
                Telefono = tel.Value.ToString(),
                Fax = fax.Value.ToString(),
                Email = email.Value.ToString(),
                Realm = realm.Value.ToString(),
                Note = note.Value.ToString(),
                CodicePasspartout = codicePasspartout.Value.ToString(),
                FlagRivenditore = flagRivenditore.Value.ToIntNull(),
                Importato = importato.Value.ToIntNull(),
                CodiceFiscale = codiceFiscale.Value.ToString(),
                PartitaIva = partitaIva.Value.ToString(),
                FlagAzPr = flagAzPr.Value.ToBoolNull(),
                UserName = userName.Value.ToString(),
                UserPass = userPass.Value.ToString(),
                Abi = abi.Value.ToString(),
                Cab = cab.Value.ToString(),
                ContoCorrente = contoCorrente.Value.ToString(),
                NomeBanca = nomeBanca.Value.ToString(),
                TipoDocumento = tipoDocumento.Value.ToString(),
                NumeroDocumento = numeroDocumento.Value.ToString(),
                IDTipoUtenteAnagrafica = iDTipoUtenteAnagrafica.Value.ToIntNull()
                #endregion
            };

        }

        /// <param name="VATCode">User VATCode(Partita IVA)</param>
        /// <param name="TaxCode">User TaxCode(Codice Fiscale)</param>
        /// <param name="customerType">1 find record with TaxCode and VATCode empty, 2 find record with TaxCode and PIVA that match the parameter passed</param>
        public Anagrafica GetAnagraficaByCodiceFiscaleExt(string VATCode, string TaxCode, int customerType)
        {
            #region ObjectParameter used in SP Call
            ObjectParameter iDAnagrafica = new ObjectParameter("iDAnagrafica", typeof(int));
            ObjectParameter codiceAnagrafico = new ObjectParameter("codiceAnagrafico", typeof(int));
            ObjectParameter codCliente = new ObjectParameter("codCliente", typeof(decimal));
            ObjectParameter password = new ObjectParameter("password", typeof(string));
            ObjectParameter codClienteDominiAruba = new ObjectParameter("codClienteDominiAruba", typeof(string));
            ObjectParameter passwordDominiAruba = new ObjectParameter("passwordDominiAruba", typeof(string));
            ObjectParameter nome = new ObjectParameter("nome", typeof(string));
            ObjectParameter cognomeRs = new ObjectParameter("cognomeRs", typeof(string));
            ObjectParameter codFisPi = new ObjectParameter("codFisPi", typeof(string));
            ObjectParameter indirizzo = new ObjectParameter("indirizzo", typeof(string));
            ObjectParameter comune = new ObjectParameter("comune", typeof(string));
            ObjectParameter cap = new ObjectParameter("cap", typeof(string));
            ObjectParameter pr = new ObjectParameter("pr", typeof(string));
            ObjectParameter stato = new ObjectParameter("stato", typeof(string));
            ObjectParameter cell = new ObjectParameter("cell", typeof(string));
            ObjectParameter tel = new ObjectParameter("tel", typeof(string));
            ObjectParameter fax = new ObjectParameter("fax", typeof(string));
            ObjectParameter email = new ObjectParameter("email", typeof(string));
            ObjectParameter realm = new ObjectParameter("realm", typeof(string));
            ObjectParameter note = new ObjectParameter("note", typeof(string));
            ObjectParameter codicePasspartout = new ObjectParameter("codicePasspartout", typeof(string));
            ObjectParameter flagRivenditore = new ObjectParameter("flagRivenditore", typeof(int));
            ObjectParameter importato = new ObjectParameter("importato", typeof(decimal));
            ObjectParameter codiceFiscale = new ObjectParameter("codiceFiscale", typeof(string));
            ObjectParameter partitaIva = new ObjectParameter("partitaIva", typeof(string));
            ObjectParameter flagAzPr = new ObjectParameter("flagAzPr", typeof(bool));
            ObjectParameter userName = new ObjectParameter("userName", typeof(string));
            ObjectParameter userPass = new ObjectParameter("userPass", typeof(string));
            ObjectParameter abi = new ObjectParameter("abi", typeof(string));
            ObjectParameter cab = new ObjectParameter("cab", typeof(string));
            ObjectParameter contoCorrente = new ObjectParameter("contoCorrente", typeof(string));
            ObjectParameter nomeBanca = new ObjectParameter("nomeBanca", typeof(string));
            ObjectParameter tipoDocumento = new ObjectParameter("tipoDocumento", typeof(string));
            ObjectParameter numeroDocumento = new ObjectParameter("numeroDocumento", typeof(string));
            ObjectParameter iDTipoUtenteAnagrafica = new ObjectParameter("iDTipoUtenteAnagrafica", typeof(string));
            #endregion

            dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByCFIVAExt(VATCode, TaxCode, customerType,
                iDAnagrafica, codiceAnagrafico, codCliente, password, codClienteDominiAruba, passwordDominiAruba, nome, cognomeRs, codFisPi, indirizzo, comune,
                cap, pr, stato, cell, tel, fax, email, realm, note, codicePasspartout, flagRivenditore, importato, codiceFiscale, partitaIva, flagAzPr, userName,
                userPass, abi, cab, contoCorrente, nomeBanca, tipoDocumento, numeroDocumento, iDTipoUtenteAnagrafica);

            if (iDAnagrafica.Value != null && iDAnagrafica.Value.ToIntNull() == null)
                return null;

            return new Anagrafica()
            {
                #region setting property values
                IDAnagrafica = (int)iDAnagrafica.Value,
                CodiceAnagrafico = codiceAnagrafico.Value.ToIntNull(),
                CodCliente = codCliente.Value.ToIntNull(),
                Password = password.Value.ToString(),
                CodClienteDominiAruba = codClienteDominiAruba.ToString(),
                PasswordDominiAruba = passwordDominiAruba.ToString(),
                Nome = nome.Value.ToString(),
                CognomeRs = cognomeRs.Value.ToString(),
                CodFisPi = codFisPi.Value.ToString(),
                Indirizzo = indirizzo.Value.ToString(),
                Comune = comune.Value.ToString(),
                Cap = cap.Value.ToString(),
                Provincia = pr.Value.ToString(),
                Stato = stato.Value.ToString(),
                Cell = cell.Value.ToString(),
                Telefono = tel.Value.ToString(),
                Fax = fax.Value.ToString(),
                Email = email.Value.ToString(),
                Realm = realm.Value.ToString(),
                Note = note.Value.ToString(),
                CodicePasspartout = codicePasspartout.Value.ToString(),
                FlagRivenditore = flagRivenditore.Value.ToIntNull(),
                Importato = importato.Value.ToIntNull(),
                CodiceFiscale = codiceFiscale.Value.ToString(),
                PartitaIva = partitaIva.Value.ToString(),
                FlagAzPr = flagAzPr.Value.ToBoolNull(),
                UserName = userName.Value.ToString(),
                UserPass = userPass.Value.ToString(),
                Abi = abi.Value.ToString(),
                Cab = cab.Value.ToString(),
                ContoCorrente = contoCorrente.Value.ToString(),
                NomeBanca = nomeBanca.Value.ToString(),
                TipoDocumento = tipoDocumento.Value.ToString(),
                NumeroDocumento = numeroDocumento.Value.ToString(),
                IDTipoUtenteAnagrafica = iDTipoUtenteAnagrafica.Value.ToIntNull()
                #endregion
            };

        }


        public CustomerInfoContactData GetAnagraficaDetails(int anagraficaID)
        {
            var customerData = new CustomerInfoContactData();
            var result = dal.ArubaTechnorailContext.USP_GetAnagraficaDetails(anagraficaID).ToList();

            if (result != null && result.Any())
            {
                return result.Select(r => new CustomerInfoContactData()
                {
                    FirstName = r.Nome,
                    LastName = r.CognomeRs,
                    StreetAddress = r.Indirizzo,
                    City = r.Comune,
                    Province = r.Pr,
                    AnagraphicCode = r.CodiceAnagrafico.HasValue ? r.CodiceAnagrafico.ToString() : null,
                    BusinessName = r.CognomeRs,
                    CountryCode = r.Stato,
                    Email = r.Email,
                    FaxNumber = r.Fax != null ? PhoneNumber.GetPhoneNumberFromString(r.Fax) : null,
                    PhoneNumber = r.Tel != null ? PhoneNumber.GetPhoneNumberFromString(r.Tel) : null,
                    MobilePhoneNumber = r.Cell != null ? PhoneNumber.GetPhoneNumberFromString(r.Cell) : null,
                    FiscalCode = r.CodiceFiscale,
                    SubjectLegalTypeID = r.IDTipoUtenteAnagrafica,
                    VatNumber1 = r.PartitaIva,
                    ZipCode = r.Cap,
                    CommLanguage = r.CommLanguage
                }).FirstOrDefault();
            }
            else
            {
                return null;
            }
        }

        public int? GetResellerID(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_GetIDRivenditore(login);

            if (result != null && result.Any())
            {
                return result.FirstOrDefault().Value;
            }
            else
            {
                return null;
            }
        }

        public CustomerResult GetCustomerByID(int customerID)
        {
            CustomerResult result = null;
            ObjectParameter errorDescription = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int));


            List<GetCustomerByID_Result> r = dal.ArubaTechnorailContext.GetCustomerByID(customerID, errorDescription, returnValue).ToList();

            if ((r != null) && (r.Any()))
            {
                var customer = r.First();
                result = new CustomerResult
                {
                    BrandCode = customer.BrandCode,
                    BrandName = customer.BrandName,
                    CompanyCode = customer.CompanyCode,
                    CompanyName = customer.CompanyName,
                    CustomerBusinessName = customer.BussinesName,
                    CustomerCode = customer.CustomerCode.ToString(),
                    CustomerFirstName = customer.FirstName,
                    CustomerLastName = customer.LastName,
                    Email = customer.Email,
                    FaxNumber = new PhoneNumber { Number = customer.FaxNumber },
                    FiscalCode = customer.FiscalCode,
                    MobilePhoneNumber = new PhoneNumber { Number = customer.MobilePhoneNumber },
                    PhoneNumber = new PhoneNumber { Number = customer.PhoneNumber },
                    UserName = customer.Login,
                    CloudUserName = customer.CloudLogin,
                    VatNumber1 = customer.VatNumber,
                    StateCode = customer.StateCode,
                    ProvinceCode = customer.ProvinceCode,
                    Commune = customer.Commune,
                    Address = customer.Address,
                    IsCloudRetailer = customer.IsCloudRetailer.Value,
                    ZipCode = customer.ZIPCode,
                    SubjectLegalTypeID = (Aruba.Business.ReadModel.Enums.SubjectLegalType)customer.CustomerTypeId.GetValueOrDefault(0)
                };
            }

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
            { throw new Exception(errorDescription.Value.ToString()); }

            return result;
        }

        public GetCustomersResult GetCustomers(int? customerTypeID = null, string userName = null, string firstName = null,
            string lastName = null, string businessName = null, string fiscalCode = null, string vatNumber = null, string countryCode = null,
            string provinceCode = null, string cityName = null, string streetAddress = null, string zipCode = null, string phoneNumber = null,
            string mobilePhoneNumber = null, string email = null, int? loginId = null, bool? onlyActive = null, int? currentPage = null, int? pageSize = null)
        {
            var result = new GetCustomersResult();
            var totRec = new ObjectParameter("TotalRecord", typeof(int));

            var customers = dal.ArubaTechnorailContext.USP_Anagrafica_GetCustomers(userName, businessName, vatNumber, loginId, customerTypeID, firstName, lastName,
                fiscalCode, countryCode, provinceCode, cityName, streetAddress, zipCode, phoneNumber, mobilePhoneNumber, email, onlyActive, currentPage, pageSize, totRec);

            if (customers != null)
            {
                result.Customers = customers.Select(customer => new CustomerResult
                {
                    BrandCode = customer.BrandCode,
                    BrandName = customer.BrandName,
                    CompanyCode = customer.CompanyCode,
                    CompanyName = customer.CompanyName,
                    CustomerBusinessName = customer.BussinesName,
                    CustomerCode = customer.LoginId.ToString(),
                    CustomerFirstName = customer.FirstName,
                    CustomerLastName = customer.LastName,
                    Email = customer.Email,
                    FaxNumber = new PhoneNumber { Number = customer.FaxNumber },
                    FiscalCode = customer.FiscalCode,
                    MobilePhoneNumber = new PhoneNumber { Number = customer.MobilePhoneNumber },
                    PhoneNumber = new PhoneNumber { Number = customer.PhoneNumber },
                    UserName = customer.Login,
                    CloudUserName = customer.CloudLogin,
                    VatNumber1 = customer.VatNumber,
                    StateCode = customer.StateCode,
                    ProvinceCode = customer.ProvinceCode,
                    Commune = customer.Commune,
                    Address = customer.Address,
                    IsCloudRetailer = customer.IsCloudRetailer.Value
                }).ToList();
            }

            result.CurrentPage = 1;
            result.TotRec = (int)totRec.Value;

            return result;
        }

        public DTO.CreatedLogin CreateLoginCerbero(int? idAnagrafica, string password, string ipAddress)
        {
            DTO.CreatedLogin result = null;
            ObjectParameter login = new ObjectParameter("Login", typeof(string));
            ObjectParameter idLogin = new ObjectParameter("IdLogin", typeof(int?));
            var setLoginCerbero = dal.ArubaTechnorailContext.USP_SETLOGIN_Cerbero(idAnagrafica, password, login, idLogin);

            if (setLoginCerbero >= 0)
            {
                result = new DTO.CreatedLogin
                {
                    IdLogin = (int?)idLogin.Value,
                    Login = (string)login.Value
                };
            }

            return result;
        }

        public DTO.FreeInternet CreateFreeInternetForLogin(int? idAnagrafica, int? idLogin, string ipAddress)
        {
            ObjectParameter freeInternetResult = new ObjectParameter("result", typeof(bool));
            ObjectParameter orderId = new ObjectParameter("orderId", typeof(int?));
            dal.ArubaTechnorailContext.USP_FreeInternet_AddNew(idAnagrafica, idLogin, ipAddress, freeInternetResult, orderId);


            DTO.FreeInternet result = new DTO.FreeInternet
            {
                Success = (bool)freeInternetResult.Value,
                OrderId = (int?)orderId.Value
            };

            return result;
        }

        public void DisableLogin(int? idAnagrafica, int? idLogin)
        {
            ObjectParameter invalidLoginResult = new ObjectParameter("Return", typeof(int));
            dal.ArubaTechnorailContext.USP_InvalidaLogin(idAnagrafica, idLogin, invalidLoginResult);
        }

        public DateTime? GetLastLoginCreationDate(string login)
        {
            return dal.ArubaTechnorailContext.USP_GetLoginCreationDate(login).FirstOrDefault();
        }

        public int? GetUserDaysOfSeniority(string login, DTO.Enums.ProductFamily? productFamily = null)
        {
            int? daysOfSeniority = null;

            switch (productFamily)
            {
                case DTO.Enums.ProductFamily.Cloud:
                    {
                        var result = dal.ArubaTechnorailContext
                            .USP_Anagrafica_GetIDLoginByLogin(login)
                            .FirstOrDefault();

                        var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(result.Value)
                            .FirstOrDefault(cc => cc.IDStato == (int)CloudServiceState.Active);

                        if (cloudComputing != null && cloudComputing.DataAttivazione.HasValue)
                        {
                            var elapsedDays = DateTime.Now.Subtract(cloudComputing.DataAttivazione.Value);
                            daysOfSeniority = Convert.ToInt32(elapsedDays.TotalDays);
                        }
                    }
                    break;
                default:
                    {
                        var loginCreatedDate = GetLastLoginCreationDate(login);
                        if (loginCreatedDate.HasValue)
                        {
                            var elapsedDays = DateTime.Now.Subtract(loginCreatedDate.Value);
                            daysOfSeniority = Convert.ToInt32(elapsedDays.TotalDays);
                        }
                    }
                    break;
            }
            return daysOfSeniority;
        }

        public MailboxDataForValidation GetMailboxDataForValidation(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_Mailbox_GetDataForValidation(orderId).
                Select(u => new MailboxDataForValidation
                {
                    ArticleID = u.ArticleID,
                    EmailExists = u.EmailExists,
                    HasLinkedServices = u.HasLinkedServices,
                    PaymentID = u.PaymentID,
                    PaymentIDFromItems = u.PaymentIDFromItems,
                    RenewOrder = u.RenewOrder,
                    IsFreeInternatValidOrder = u.IsFreeInternatValidOrder
                }).Single();
        }

        public bool UpdateMailboxEmailAndPassword(int orderID, string login, string email, int createMode)
        {
            int? freeInternetID = null;
            ObjectParameter result = new ObjectParameter("InternetFreeID", typeof(int?));

            // password forzata a seguito del task SWALSD-308
            dal.ArubaTechnorailContext.USP_Mailbox_UpdateEmail(orderID, login, email, "arubaaruba", createMode, result);

            if (result.Value != DBNull.Value && result.Value != null)
            {
                freeInternetID = (int?)result.Value;
            }

            return freeInternetID != null ? true : false;
        }

        public int UpdateIdAnagraficaLogin(string login, int newIdAnagrafica)
        {
            return dal.ArubaTechnorailContext.USP_Update_IdAnagrafica_Login(login, newIdAnagrafica);
        }

        public int? InsertRelocationLoginAnagrafica(string login, int oldIdAnagrafica, int newIdAnagrafica)
        {
            int? relocationLoginAnagraficaID = null;
            ObjectParameter result = new ObjectParameter("IDRelocationLoginAnagrafica", typeof(int?));
            dal.ArubaTechnorailContext.USP_Insert_RelocationLoginAnagrafica(login, oldIdAnagrafica, newIdAnagrafica, result);

            if (result.Value != DBNull.Value && result.Value != null)
            {
                relocationLoginAnagraficaID = (int?)result.Value;
            }

            return relocationLoginAnagraficaID;
        }


        public bool CheckNewMailBoxAvailability(string mailboxQueryStringParams)
        {
            string cgiUrl = string.Format(ConfigurationManager.AppSettings["CheckNewMailBoxCgiUrl"], mailboxQueryStringParams);
            XDocument doc = XDocument.Load(cgiUrl);

            var nodes = doc
                        .Root
                        .Descendants()
                        .Where(e => e.Name.LocalName == "center")
                        .ToList();

            var responseNode = nodes[0];
            var availabilityNode = nodes[1];

            if (nodes == null || nodes.Count() < 2)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_MAILBOX_CHECK_AVAILABILITY_INVALID_RESPONSE);
            }

            if (!string.Equals(responseNode.Value, "ok", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_MAILBOX_CHECK_AVAILABILITY.AddPar(responseNode.Value));
            }

            return string.Equals(availabilityNode.Value, "EntityDoesNotExists", StringComparison.InvariantCultureIgnoreCase);
        }


        public MailboxAruba GetMailBoxInfo(string mailboxName)
        {
            return dal.ArubaTechnorailContext.USP_Mailbox_GetMailboxAruba(mailboxName)
                .Select(mb => new MailboxAruba()
                {
                    CustomerId = mb.IdAnagrafica,
                    Email = mb.Email,
                    Login = mb.Login,
                    LoginId = mb.IdLogin
                }).FirstOrDefault();
        }

        public bool ExistsFiscalCode(string fiscalCode)
        {
            var result = dal.ArubaTechnorailContext.USP_ExistsFiscalCode(fiscalCode);
            var exists = result.FirstOrDefault();
            return exists.HasValue;
        }

        public bool ExistsVatNumber(string vatNumber, string countryCode)
        {
            var result = dal.ArubaTechnorailContext.USP_ExistsVatNumber(vatNumber, countryCode);
            var exists = result.FirstOrDefault();
            return exists.HasValue;
        }



        public int? GetAnagraficaIDByLoginId(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLoginId(loginId).SingleOrDefault();
        }

        public LoginInfo GetLoginByLoginId(int loginId)
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByLoginId(loginId).
                Select(u => new LoginInfo
                {
                    IDLogin = u.IDLogin,
                    IDAnagrafica = u.IDAnagrafica,
                    Login = u.Login
                }).Single();
        }

        public string GetCloudComputingUsernameByLoginId(int loginId)
        {
            string userName = string.Empty;
            var cloudcomputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(loginId).OrderBy(x => x.IDStato).FirstOrDefault();
            if (cloudcomputing != null)
                userName = cloudcomputing.Username;

            return userName;
        }

        public ProvinceInfo GetProvinceInfoByProvinceCode(string code)
        {
            return dal.ArubaTechnorailContext.USP_Geography_GetProvinceInfoByProvinceCode(code).
                Select(u => new ProvinceInfo
                {
                    IdProvince = u.IdProvince,
                    Name = u.Nome,
                    Code = u.Sigla
                }).Single();
        }



        public SubjectInfo GetSubjectInfo(int loginId)
        {
            var login = GetLoginByLoginId(loginId);
            var anagraficaID = login.IDAnagrafica;

            if (anagraficaID == null)
            {
                //throw new Exception("No Customers found with this IdLogin");
                return null;
            }
            var customer = GetAnagraficaDetails(anagraficaID ?? 0);
            if (customer == null)
            {
                //throw new Exception("No Customers found with this IdLogin");
                return null;
            }

            SubjectInfo subject = new SubjectInfo();
            var legalType = customer.SubjectLegalTypeID ?? (int)Business.ReadModel.Enums.SubjectLegalType.Unknown;
            subject.Username = login.Login;

            switch (legalType)
            {
                case (int)Business.ReadModel.Enums.SubjectLegalType.Individual:
                    subject.Name = (customer.LastName ?? "") + " " + (customer.FirstName ?? "");
                    subject.Code = customer.FiscalCode ?? "";
                    break;

                case (int)Business.ReadModel.Enums.SubjectLegalType.Company_Business:
                case (int)Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness:
                case (int)Business.ReadModel.Enums.SubjectLegalType.Other:
                    subject.Name = customer.BusinessName ?? "";
                    subject.Code = customer.VatNumber1 ?? "";
                    break;

                case (int)Business.ReadModel.Enums.SubjectLegalType.Freelance:
                    subject.Name = (customer.LastName ?? "") + " " + (customer.FirstName ?? "");
                    subject.Code = customer.VatNumber1;
                    break;

                case (int)Business.ReadModel.Enums.SubjectLegalType.Unknown:
                default:

                    if (string.IsNullOrEmpty(customer.VatNumber1))
                    {
                        subject.Name = (customer.LastName ?? "") + " " + (customer.FirstName ?? "");
                        subject.Code = customer.FiscalCode ?? "";
                    }
                    else
                    {
                        subject.Name = customer.BusinessName ?? "";
                        subject.Code = customer.VatNumber1 ?? "";
                    }
                    break;
            }

            return subject;

        }

        public bool CanRelocateLoginAnagrafica(int idLogin)
        {
            var loginInfo = dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByLoginId(idLogin).FirstOrDefault();
            if (loginInfo == null) return false;

            var anagrafica = dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(loginInfo.IDAnagrafica).FirstOrDefault();
            if (anagrafica == null) return false;

            //Cloud
            var cloudCompanies = ConfigurationManager.AppSettings["Relocate_Anagrafica_Login_CloudCompanies"].ToListInt(',');
            var cloudComputingService = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .FirstOrDefault();

            if (
                (
                    (cloudComputingService != null && cloudComputingService.CompanyID.HasValue && cloudCompanies.Contains(cloudComputingService.CompanyID.Value)) ||
                    (cloudComputingService != null && cloudComputingService.ParentCompanyID.HasValue && cloudCompanies.Contains(cloudComputingService.ParentCompanyID.Value))
                ) &&
                (
                    (
                        (string.IsNullOrWhiteSpace(anagrafica.CodiceFiscale)) &&
                        (anagrafica.IDTipoUtenteAnagrafica == 1)
                    ) ||
                    (
                        (string.IsNullOrWhiteSpace(anagrafica.PartitaIva)) &&
                        (anagrafica.IDTipoUtenteAnagrafica != 1)
                    )

                )
               )
            {
                return true;
            }

            return false;
        }

        public bool IsCloudMigratedCustomer(int idLogin)
        {
            var loginInfo = dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByLoginId(idLogin).FirstOrDefault();
            if (loginInfo == null) return false;

            var anagrafica = dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(loginInfo.IDAnagrafica).FirstOrDefault();
            if (anagrafica == null) return false;

            //Cloud
            var cloudCompanies = ConfigurationManager.AppSettings["CloudCompanies_Migrated"].ToListInt(',');
            var cloudComputingService = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .FirstOrDefault();

            if (
                (cloudComputingService != null && cloudComputingService.CompanyID.HasValue && cloudCompanies.Contains(cloudComputingService.CompanyID.Value)) ||
                (cloudComputingService != null && cloudComputingService.ParentCompanyID.HasValue && cloudCompanies.Contains(cloudComputingService.ParentCompanyID.Value))
               )

            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Check VAT number
        /// </summary>
        /// <param name="countryCode">The country code (eg. IT/GB/GR etc...)</param>
        /// <param name="vatNumber">The VAT number: it should contains country code or not (eg. FR84928863517 or 84928863517)</param>
        /// <param name="forceNoCallVIES">If set to true the validation is made using cache stored in Technorail DB</param>
        /// <param name="includeDetails">If set to true include the VAT validation history</param>
        /// <returns></returns>
        public ValidationVatNumberVIES ValidateVatNumberVIES(string countryCode, string vatNumber, bool forceNoCallVIES = false, bool includeDetails = false)
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            var countryCodeToCheck = countryCode.ToUpper();

            //Fix isoCodes
            if (countryCodeToCheck == "GR")
            {
                countryCodeToCheck = "EL";
            }

            vatNumber = VatNumberHelper.GetVatNumberWithoutPrefix(countryCodeToCheck, vatNumber);

            if (custReadModelInterface.IsCountryInEU(countryCode) == true)
            {
                var validationExist = dal.ArubaTechnorailContext.USP_Get_VIESValidation(countryCode, vatNumber)
                .Select(v => new ValidationVatNumberVIES()
                {
                    State = (Business.ReadModel.Enums.ValidationVatNumberVIESState)v.State,
                    NRetry = v.NRetry,
                    LastCheckDate = v.LastCheckDate,
                    VIESValidationsID = v.VIESValidationsID,
                    LastChangeOperator = v.LastChangeOperator
                })
                .FirstOrDefault();

                if (validationExist != null && (validationExist.State == Business.ReadModel.Enums.ValidationVatNumberVIESState.Valid || forceNoCallVIES))
                {

                    if (includeDetails)
                    {
                        var VIESValidationDetails = dal.ArubaTechnorailContext.USP_Get_VIESValidationDetails(validationExist.VIESValidationsID);
                        var VIESValidationDetailsList = VIESValidationDetails.Select(d => new Aruba.Business.ReadModel.VIESValidationDetails
                        {
                            Date = d.Date,
                            Operator = d.Operator,
                            Message = d.Message,
                            State = (Business.ReadModel.Enums.ValidationVatNumberVIESState)d.State,
                            VIESValidationDetailsID = d.VIESValidationDetailsID,
                            VIESValidationsID = d.VIESValidationsID
                        }).ToList();
                        validationExist.VIESValidationDetailsList = VIESValidationDetailsList;
                    }

                    return validationExist;
                }
                else if (forceNoCallVIES)
                {
                    return null;
                }

                bool isValid = false;
                string name = string.Empty;
                string address = string.Empty;
                string message = null;
                bool exceptionThrown = false;
                int nRetry;
                Business.ReadModel.Enums.ValidationVatNumberVIESState state;

                try
                {
                    var serviceManager = new ServiceManager();
                    var checkVatService = serviceManager.GetCheckVatService();
                    var vatNumberForCall = vatNumber.ToUpper();
                    var result = checkVatService.checkVat(ref countryCodeToCheck, ref vatNumberForCall, out isValid, out name, out address);
                    message = result;
                }
                catch (Exception ex)
                {
                    message = ex.Message ?? string.Empty;
                    exceptionThrown = true;
                }
                finally
                {
                    if (isValid)
                    {
                        state = Business.ReadModel.Enums.ValidationVatNumberVIESState.Valid;
                    }
                    else if (exceptionThrown)
                    {
                        state = Business.ReadModel.Enums.ValidationVatNumberVIESState.ServiceError;
                    }
                    else
                    {
                        state = Business.ReadModel.Enums.ValidationVatNumberVIESState.Invalid;
                    }

                    var nRetryOut = new ObjectParameter("NRetry", typeof(int));
                    dal.ArubaTechnorailContext.USP_Insert_VIESValidation(countryCode, vatNumber, message, (int)state, null, nRetryOut);
                    nRetry = Convert.ToInt32(nRetryOut.Value);
                }

                return new ValidationVatNumberVIES()
                {
                    State = state,
                    NRetry = nRetry,
                    LastCheckDate = DateTime.Now
                };
            }
            else
            {
                return new ValidationVatNumberVIES()
                {
                    State = Business.ReadModel.Enums.ValidationVatNumberVIESState.CountryNotInEU,
                    LastCheckDate = DateTime.Now,
                    NRetry = 0
                };
            }


        }

        public VatNumberInfo GetVatNumberInfo(string customerCode)
        {
            var idAnagrafica = customerCode.ToInt();
            if (idAnagrafica == 0)
                throw new Exception("customerCode not valid: " + customerCode);

            var custreadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagrafica = custreadModelInterface.GetCustomerOldArchByidAnagrafica(idAnagrafica);
            if (anagrafica == null)
                throw new Exception("anagrafica not found ");

            var vatNumber = anagrafica.ContactData.VatNumber1.RemoveWhitespacesSmart();
            var countryCode = anagrafica.ContactData.CountryCode;
            if (string.IsNullOrWhiteSpace(vatNumber))
                throw new Exception("vatNumber is null");


            var VatNumberInfo = new VatNumberInfo()
            {
                ValidationVatNumberVIES = ValidateVatNumberVIES(countryCode, vatNumber, false, true)
            };

            VatNumberInfo.VatNumber = vatNumber;

            return VatNumberInfo;
        }

        public int? GetCustomerCloudCompany(int idLogin)
        {
            var loginInfo = dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByLoginId(idLogin).FirstOrDefault();
            if (loginInfo == null) return null;

            var anagrafica = dal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(loginInfo.IDAnagrafica).FirstOrDefault();
            if (anagrafica == null) return null;

            //Cloud
            var cloudComputingService = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .FirstOrDefault();

            if (cloudComputingService != null && cloudComputingService.CompanyID.HasValue)
            {
                if (cloudComputingService.ParentCompanyID.HasValue)
                {
                    return cloudComputingService.ParentCompanyID;
                }
                else
                {
                    return cloudComputingService.CompanyID;
                }
            }

            return null;
        }

        public InvoicesResult GetInvoices(int idAnagrafica, string fiscalCode, string vatNumber, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            List<InvoiceDetails> invoices = GetInvoices(idAnagrafica, fiscalCode, vatNumber);
            var sortedInvoices = invoices.OrderByAndSort(sortBy, sortMode, currentPage, pageSize);

            return new InvoicesResult
            {
                CurrentPage = currentPage,
                TotRec = invoices.Count,
                InvoicesList = sortedInvoices
            };
        }



        public string GetInvoiceAsPDF(int documentId, int idAnagrafica, string fiscalCode, string vatNumber)
        {
            List<InvoiceDetails> invoices = GetInvoices(idAnagrafica, fiscalCode, vatNumber);

            if (invoices == null || !invoices.Exists(invoice => invoice.DocumentId == documentId))
                throw new UnauthorizedAccessException("Customer isn't owner of this invoice");

            using (var invoicesService = new ServiceManager().GetWsInvoicesService())
            {
                var document = invoicesService.PdfBase64(documentId);
                if (document == null)
                    throw new InvalidOperationException();

                if (!string.IsNullOrEmpty(document.DescrizioneErrore))
                    throw new InvalidOperationException(document.DescrizioneErrore);

                return document.Valore;
            }
        }

        public List<FiscalData> GetFicalCodesAndVatNumbers(int idAnagrafica)
        {
            using (var invoicesService = new ServiceManager().GetWsInvoicesService())
            {
                List<FiscalData> fiscalDataList = new List<FiscalData>();
                var list = invoicesService.ElencoPivaCF(idAnagrafica);
                if (list == null)
                    throw new InvalidOperationException();

                if (!string.IsNullOrEmpty(list.DescrizioneErrore))
                    throw new InvalidOperationException(list.DescrizioneErrore);

                foreach (var item in list.Valore)
                {
                    fiscalDataList.Add(new FiscalData
                    {
                        FiscalCode = item.cf,
                        VatNumber = item.pIva
                    });

                }
                return fiscalDataList;
            }
        }



        private List<InvoiceDetails> GetInvoices(int idAnagrafica, string fiscalCode, string vatNumber)
        {
            string cacheKey = string.Format("Invoice_{0}_{1}_{2}", idAnagrafica, fiscalCode, vatNumber);
            int cacheExpiredInMinutes = ConfigurationManager.AppSettings["TokenExpiry"].ToInt(30);
            List<InvoiceDetails> invoices = (List<InvoiceDetails>)MemoryCache.Default.Get(cacheKey);
            if (invoices == null)
            {
                using (var invoicesService = new ServiceManager().GetWsInvoicesService())
                {
                    invoices = new List<InvoiceDetails>();
                    var list = invoicesService.ElencoFatture(idAnagrafica, vatNumber ?? string.Empty, fiscalCode ?? string.Empty);
                    if (list == null)
                        throw new InvalidOperationException();

                    if (!string.IsNullOrEmpty(list.DescrizioneErrore))
                        throw new InvalidOperationException(list.DescrizioneErrore);

                    foreach (var item in list.Valore)
                    {
                        invoices.Add(new InvoiceDetails
                        {
                            DocumentDate = item.DataDocumento,
                            DocumentId = item.idDoc,
                            DocumentNumber = item.NumeroDocumento,
                            LastRequestDate = item.DataUltimaRichiesta,
                            NumberDownloads = item.NScaricata,
                            Amount = item.TotDaPagare
                        });

                    }
                    if (invoices.Count > 0)
                    {
                        CacheItemPolicy policy = new CacheItemPolicy { SlidingExpiration = TimeSpan.FromMinutes(cacheExpiredInMinutes) };
                        MemoryCache.Default.Set(cacheKey, invoices, policy);
                    }
                }
            }
            return invoices;
        }

        public List<string> GetLoginsByIdAnagrafica(int idAnagrafica)
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByIdAnagrafica(idAnagrafica).ToList();
        }

        public bool IsAllowed(string login)
        {
            var item = dal.ArubaTechnorailContext.USP_GetBlackListItem(login)
                .Select(e => new BlackListItem
                {
                    IDBlackList = e.IDBlackList,
                    TestoDaBannare = e.TestoDaBannare,
                    SoloRinnovo = e.SoloRinnovo
                })
                .SingleOrDefault();

            return item == null;
        }

        public UserServiceNote GetUserServiceNote(int serviceNoteID)
        {
            UserServiceNote r = null;
            var res = dal.ArubaTechnorailContext.USP_GetUserServiceNote(serviceNoteID).SingleOrDefault();
            if (res != null)
            {
                r = new UserServiceNote()
                {
                    CreationDate = res.CreationDate.Value,
                    DeletionDate = res.DeletionDate,
                    LastUpdateDate = res.LastUpdateDate,
                    Note = res.Note,
                    NoteType = res.NoteType,
                    ServiceID = res.ServiceID.Value,
                    UserServiceNoteID = res.UserServiceNoteID.Value,
                    ServiceTypeID = res.ServiceTypeID.Value,
                    ServiceType = res.ServiceType
                };
            }
            return r;
        }

        public List<UserServiceNote> GetUserServiceNotes(int serviceID, string serviceType, string noteType)
        {
            var r = new List<UserServiceNote>();
            var res = dal.ArubaTechnorailContext.USP_GetUserServiceNotes(serviceID, serviceType, noteType).ToList();

            res.ForEach(x => r.Add(new UserServiceNote()
            {
                CreationDate = x.CreationDate.Value,
                DeletionDate = x.DeletionDate,
                LastUpdateDate = x.LastUpdateDate,
                Note = x.Note,
                NoteType = x.NoteType,
                ServiceID = x.ServiceID.Value,
                UserServiceNoteID = x.UserServiceNoteID.Value,
                ServiceTypeID = x.ServiceTypeID.Value,
                ServiceType = x.ServiceType
            }));
            return r;
        }

        public int GetCustomerActiveServiceCount(int idAnagrafica)
        {
            return dal.ArubaTechnorailContext.USP_GetCustomerActiveServices(idAnagrafica).SingleOrDefault() ?? 0;
        }

        public List<int> GetCustomersWithActiveServices()
        {
            return dal.ArubaTechnorailContext.USP_GetCustomersWithActiveServices().Select(a => a.Value).ToList();
        }

        public int? GetIDLoginByLogin(string login)
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(login).SingleOrDefault();
        }

        public CustomerModifiedData GetCustomerModifiedDataByGuid(Guid guidChange)
        {
            var daysBeforeMod = ConfigurationManager.AppSettings.Get("DisconoscimentoDaysBeforeMod").ToInt(7);
            var daysDurationLink = ConfigurationManager.AppSettings.Get("DisconoscimentoDaysDurationLink").ToInt(7);

            return dal.ArubaTechnorailContext.USP_Anagrafica_GetModifiedDataByGuid(guidChange, daysBeforeMod).Select(a =>
                new CustomerModifiedData()
                {
                    DataChange = a.DataChange == null ? new DateTime() : a.DataChange.Value,
                    IpChange = a.IpChange,
                    LoginChange = a.LoginChange,
                    NewCell = a.NewCell,
                    NewEmail = a.NewEmail,
                    OldCell = a.OldCell,
                    OldCustomerLogId = a.IDAnagraficaVecchia == null ? 0 : a.IDAnagraficaVecchia.Value,
                    OldEmail = a.OldEmail,
                    CommLanguage = a.CommLanguage,
                    CustomerId = a.IDAnagrafica == null ? 0 : a.IDAnagrafica.Value,
                    PublicUrl = a.UrlPubblico,
                    NotificationJustSent = a.NotificaInviataDisconoscimento ?? false,
                    DeviceChange = a.DeviceChange,
                    DisconoscimentoJustDone = a.DisconoscimentoEffettuato ?? false,
                    DisconoscimentoLinkExpired = a.DataChange == null ? true : a.DataChange.Value.AddDays(daysDurationLink) < DateTime.Now
                }).FirstOrDefault();
        }

        public List<CustomerLoginIds> GetCustomerIdsByFiscalData(string fiscalCode, string vatNumber)
        {
            return dal.ArubaTechnorailContext.USP_GetCustomerIdsByFiscalData(fiscalCode, vatNumber).Select(c => new CustomerLoginIds()
            {
                CustomerId = c.IDAnagrafica,
                LoginId = c.IDLogin,
                Login = c.Login
            }).ToList();
        }

        public List<DisconoscimentoQueueToProcessItem> GetDisconoscimentoQueueToProcessItems()
        {
            return dal.ArubaTechnorailContext.USP_Anagrafica_GetDisconoscimentoQueueToProcess().Select(a =>
                new DisconoscimentoQueueToProcessItem()
                {
                    CustomerDisconoscimentoQueueItemId = a.IdAnagraficaDisconoscimentoQueue,
                    DataInsert = a.DataInsert,
                    GuidChange = a.GuidChange,
                    OldCustomerLogId = a.IdAnagraficaVecchia
                }
            ).ToList();
        }

        public int InsertSimpleCustomer(string email, string mobilePhoneNumber)
        {
            ObjectParameter errorDescription = new ObjectParameter("descErrore", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("returnValue", typeof(int?));
            dal.ArubaTechnorailContext.USP_Anagrafica_InserisciAnagraficaSemplice(mobilePhoneNumber, email, errorDescription, returnValue);

            int idAnagrafica;
            if (returnValue.Value != DBNull.Value && returnValue.Value != null)
            {
                idAnagrafica = (int)returnValue.Value;
            }
            else
            {
                throw new InvalidOperationException(errorDescription.Value.ToString());
            }

            return idAnagrafica;
        }

        public List<DatiIntestatarioServizi> GetDatiIntestatarioServizi(string nomeTabServizio = null, string ragioneSociale = null, string codiceFiscale = null, string partitaIva = null, string documentoIdentita = null, string provincia = null, string stato = null, string email = null, bool? flagDocumentazioneValidata = null, int? iDAnagrafica = null, int? iDTipoUtente = null)
        {
            return dal.ArubaTechnorailContext.USP_Get_STD_DatiIntestatarioServizi(nomeTabServizio,
                                                                                  ragioneSociale,
                                                                                  codiceFiscale,
                                                                                  partitaIva,
                                                                                  documentoIdentita,
                                                                                  provincia,
                                                                                  stato,
                                                                                  email,
                                                                                  flagDocumentazioneValidata,
                                                                                  iDAnagrafica,
                                                                                  iDTipoUtente)
                                             .Select(x => new DatiIntestatarioServizi()
                                             {
                                                 IDTabServizio = x.IDTabServizio,
                                                 NomeTabServizio = x.NomeTabServizio,
                                                 IDDatiIntestatarioServizio = x.IDDatiIntestatarioServizio,
                                                 Nome = x.Nome,
                                                 CognomeRs = x.CognomeRs,
                                                 RagioneSociale = x.RagioneSociale,
                                                 CodiceFiscale = x.CodiceFiscale,
                                                 PartitaIva = x.PartitaIva,
                                                 DocumentoIdentita = x.DocumentoIdentita,
                                                 Indirizzo = x.Indirizzo,
                                                 Comune = x.Comune,
                                                 Cap = x.Cap,
                                                 Pr = x.Pr,
                                                 Stato = x.Stato,
                                                 Nazionalita = x.Nazionalita,
                                                 Tel = x.Tel,
                                                 Fax = x.Fax,
                                                 NumeroCellulare = x.NumeroCellulare,
                                                 Email = x.Email,
                                                 PivaRiferimento = x.PivaRiferimento,
                                                 AziendaRiferimento = x.AziendaRiferimento,
                                                 Sesso = x.Sesso,
                                                 DataNascita = x.DataNascita,
                                                 Comunenascita = x.Comunenascita,
                                                 ProvinciaNascita = x.ProvinciaNascita,
                                                 NazioneNascita = x.NazioneNascita,
                                                 FlagDocumentazioneValidata = x.FlagDocumentazioneValidata,
                                                 DataDocumentazioneValidata = x.DataDocumentazioneValidata,
                                                 LastUpdate = x.LastUpdate,
                                                 IDAnagrafica = x.IDAnagrafica,
                                                 IDTipoUtenteInt = x.IDTipoUtenteInt,
                                                 DescrizioneUtenteInt = x.DescrizioneUtenteInt,
                                                 IdTipoFlussoRiconoscimento = x.IdTipoFlussoRiconoscimento
                                             })
                                             .ToList();
        }
        public List<int?> GetIdLoginByIdAnagrafica(int idAnagrafica)
        {

            return dal.ArubaTechnorailContext.USP_GetIdLoginByIdAnagrafica(idAnagrafica).ToList();

        }
        public List<Business.ReadModel.CUST.ServiceInfo> GetCustomerAreaServiceIdListByIdLogin(string idLogins)
        {

            return dal.ArubaTechnorailContext.USP_GetCustomerAreaServiceIdListByIdLogin(idLogins)
                                             .Select(x => new Business.ReadModel.CUST.ServiceInfo()
                                             {
                                                 Id = x.Serviceid,
                                                 Name = x.ServiceType
                                             }).ToList();

        }

        public List<KeyValuePair<int, string>> GetBusinessEmailsByUserIds(string userIds)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetBusinessEmailsByUserIds(userIds).Select(ui => new KeyValuePair<int, string>(ui.UserID.Value, ui.BusinessEmail)).ToList();
        }

        public bool HasCustomerPecAAA(int? idAnagrafica)
        {
            ObjectParameter returnValue = new ObjectParameter("ReturnValue", typeof(int?));
            int? returnValueInt = 0;
            dal.ArubaTechnorailContext.USP_ArubaPec_IsAssociatedWithCustomer(idAnagrafica, returnValue);

            if (returnValue.Value != DBNull.Value && returnValue.Value != null)
            {
                 returnValueInt = (int?)returnValue.Value;
            }

            return returnValueInt.HasValue && returnValueInt == 1 ? true : false;

}        public List<USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result> GetBonificheTipoGiuridicoToProcess()
        {

            return dal.ArubaTechnorailContext.USP_Anagrafica_GetBonificheTipoGiuridicoToProcess().ToList();

        }
        public int UpdateBonifica(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result data)
        {

            return dal.ArubaTechnorailContext.USP_Anagrafica_UpdateBonifica(data.IdBonificaTipoGiuridico,
                data.Processato, data.Scarto, data.MotivoScarto, data.IdTipoUtente, 
                data.DumpRisposta, data.RagioneSociale, data.PartitaIva, data.CodiceFiscale, data.NomeCognome, data.Sospetto);

        }
    }
}

