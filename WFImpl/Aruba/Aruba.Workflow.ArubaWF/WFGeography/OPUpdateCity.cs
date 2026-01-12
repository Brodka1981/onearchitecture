using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFGeography
{
    public class OPUpdateCity : OperationBase<DTO.ModifiedCity, ReadModel.City, UpdateCityValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCity(DTO.ModifiedCity parameter) : base(parameter) { }

        public override void Run()
        {
            var technoCustomerReadInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCustomerModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            var customerModelInterface = new CUST_ModelInterface(UserContext);

            try
            {
                //I get the provinceId of provinceCode in technorail
                if (!string.IsNullOrEmpty(Parameter.ProvinceCode))
                {
                    var provinceInfo = technoCustomerReadInterface.GetProvinceInfoByProvinceCode(Parameter.ProvinceCode);

                    if (provinceInfo != null)
                    {
                        //Begin the transaction
                        technoCustomerModelInterface.BeginTransaction();
                        customerModelInterface.BeginTransaction();

                        var transationProvinceCommSys = customerModelInterface.GetOrAddProvince(provinceInfo.Code, provinceInfo.Name);
                        //I check if the province has been found or added
                        if (transationProvinceCommSys.ReturnValue == -1)
                        {
                            throw new InvalidOperationException(transationProvinceCommSys.DescErrore);
                        }

                        //I proceed now with the update of city in technorail
                        if (!Parameter.IsCommSys)
                        {
                            var modifiedTechnorail = new DTO.ModifiedCityTechnorail
                            {
                                //La stored prevede anche la possibilità di cambio del NomeComune, ma non essendo passato come parametro (Parameter), rimarrà quello derivato dalla create
                                IDComuni = Parameter.CityID,
                                IDProvince = provinceInfo.IdProvince,
                                CodiceCatastaleOld = Parameter.CodiceCatastaleOld,
                                CodiceCatastaleNew = Parameter.CodiceCatastaleNew,
                                CAP = Parameter.CAP,
                                Prefix = Parameter.Prefix,
                                IsSuppressed = Parameter.IsSuppressed,
                                IstatCode = Parameter.IstatCode,
                                IDRegione = Parameter.IDRegione,
                                Username = Parameter.Username
                            };

                            var transationTechnorailUpdate = technoCustomerModelInterface.UpdateCity(modifiedTechnorail);
                            if (transationTechnorailUpdate.ReturnValue == -1)
                            {
                                throw new InvalidOperationException(transationTechnorailUpdate.DescErrore);
                            }
                        }

                        DTO.ModifiedCityCommSys modifiedCommSys = new Business.DTO.ModifiedCityCommSys
                        {
                            IDProvince = transationProvinceCommSys.ReturnValue,
                            CodiceCatastaleNew = Parameter.CodiceCatastaleNew,
                            CodiceCatastaleOld = Parameter.CodiceCatastaleOld,
                            IsSuppressed = Parameter.IsSuppressed
                        };
                        //If technorail succeded then I update commsys
                        var transationCommSysUpdate = customerModelInterface.UpdateCity(modifiedCommSys);
                        if (transationCommSysUpdate.ReturnValue == -1)
                        {
                            throw new InvalidOperationException(transationCommSysUpdate.DescErrore);
                        }

                        //Success
                        Result = new ReadModel.City
                        {
                            Code = Parameter.CodiceCatastaleNew
                        };

                        if (!Parameter.IsCommSys)
                        {
                            technoCustomerModelInterface.CommitTransaction();
                        }
                        customerModelInterface.CommitTransaction();

                        var confModelInterface = new CONF_ModelInterface(UserContext);
                        confModelInterface.UpdateCacheDateForCompany(new DTO.CacheManagerConfig { CompanyCode = "ARUBA", CacheName = "GetCountries", CacheDate = DateTime.Now });
                    }
                }

            }
            catch (WorkflowOperationException wex)
            {
                if (!Parameter.IsCommSys)
                {
                    technoCustomerModelInterface.RollbackTransaction();
                }
                customerModelInterface.RollbackTransaction();
                throw wex;
            }
            catch (InvalidOperationException iv)
            {
                //Ritorno la description derivante dalla chiamta alla Stored
                if (!Parameter.IsCommSys)
                {
                    technoCustomerModelInterface.RollbackTransaction();
                }
                customerModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesGeography.ERR_USP_INVALIDOPERATIONCITYUPDATE.AddPar(iv.Message))
                {
                    SystemException = iv
                };
            }
            catch (Exception e)
            {
                if (!Parameter.IsCommSys)
                {
                    technoCustomerModelInterface.RollbackTransaction();
                }
                customerModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesGeography.ERR_CITY_UPDATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }


    }
}
