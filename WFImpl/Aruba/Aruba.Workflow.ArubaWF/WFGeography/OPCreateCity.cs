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
    public class OPCreateCity : OperationBase<DTO.NewCity, ReadModel.City, CreateCityValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateCity(DTO.NewCity parameter) : base(parameter) { }

        public override void Run()
        {
            var technoCustomerReadInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCustomerModelInterface = new TECHNO_CUST_ModelInterface(UserContext);
            var customerModelInterface = new CUST_ModelInterface(UserContext);

            try
            {
                if (!string.IsNullOrEmpty(Parameter.ProvinceCode))
                {
                    var provinceInfo = technoCustomerReadInterface.GetProvinceInfoByProvinceCode(Parameter.ProvinceCode);
                    //I add the new city to technorail
                    customerModelInterface.BeginTransaction();
                    if (!Parameter.IsCommSys)
                    {
                        var newCityTechnorail = DTO.NewCityTechnorail.CreateFromNewCity(Parameter, provinceInfo.IdProvince);

                        technoCustomerModelInterface.BeginTransaction();


                        var transationTechnorailResult = technoCustomerModelInterface.CreateCity(newCityTechnorail);

                        if (transationTechnorailResult.ReturnValue == -1)
                        {
                            throw new InvalidOperationException(transationTechnorailResult.DescErrore);
                        }
                    }

                    //If technorail succeded then I add the new city to commsys

                    //I check the province in commsys
                    var transationCommSysGetAddProvince = customerModelInterface.GetOrAddProvince(provinceInfo.Code, provinceInfo.Name);
                    if (transationCommSysGetAddProvince.ReturnValue == -1)
                    {
                        throw new InvalidOperationException(transationCommSysGetAddProvince.DescErrore);
                    }

                    var newCityCommSys = DTO.NewCityCommSys.CreateFromNewCity(Parameter, transationCommSysGetAddProvince.ReturnValue);
                    var transationCommsysResult = customerModelInterface.CreateCity(newCityCommSys);

                    if (transationCommsysResult.ReturnValue == -1)
                    {
                        throw new InvalidOperationException(transationCommsysResult.DescErrore);
                    }

                    //Success
                    Result = new ReadModel.City
                    {
                        Code = Parameter.CodiceCatastale,
                        NameEnglish = Parameter.Name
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
                throw new WorkflowOperationException(MessageCodesGeography.ERR_USP_INVALIDOPERATIONCITYCREATE.AddPar(iv.Message))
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
