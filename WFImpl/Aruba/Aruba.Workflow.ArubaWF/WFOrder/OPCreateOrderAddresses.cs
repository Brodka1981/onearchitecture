using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPCreateOrderAddresses : OperationBase<DTO.CustomerOrderInternal, ReadModel.OrderAddressIds, NullWorkflowOperationValidator<DTO.CustomerOrderInternal>>
    {
        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateOrderAddresses(DTO.CustomerOrderInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {                      
                
                Result = new ReadModel.OrderAddressIds(){
                    NewAddressIds = new List<int>(),
                    ExistingAddressIds = new List<int>()
                };                          
                
                var modelInterface = new COMM_ModelInterface(UserContext);
                var customerModelInterface = new CUST_ModelInterface(UserContext);

                Result.NewAddressIds.AddRange(modelInterface.InsertCustomerAddresses(Parameter.OrderCustomerIdentities, ContextUserName, Parameter.Order.CustomerCode));
                
                Result.ExistingAddressIds.AddRange(
                    Parameter.OrderCustomerIdentities.Where(i => i.ExistingCustomerIdentityID != null && i.ExistingCustomerIdentityID>0)
                    .Select(o => o.ExistingCustomerIdentityID.GetValueOrDefault()).ToList()); 
                
                //Insert also OwnerData and OwnerDataLegalRepresentative
                    
                if (Parameter.OwnerData != null)
                {
                    int customerIdentityID = customerModelInterface.InsertCustomerContactData(ContextUserName, Parameter.OwnerData, Parameter.Order.CustomerCode, CustomerIdentityType.OwnerData);

                    if (customerIdentityID > 0)
                    {
                        Result.ExistingAddressIds.Add(customerIdentityID);
                    }
                }
                
                if (Parameter.OwnerDataLegalRepresentative != null)
                {
                    int customerIdentityID = customerModelInterface.InsertCustomerContactData(ContextUserName, Parameter.OwnerDataLegalRepresentative, Parameter.Order.CustomerCode, CustomerIdentityType.OwnerDataLegalRepresentative);

                    if (customerIdentityID > 0)
                    {
                        Result.ExistingAddressIds.Add(customerIdentityID);
                    }
                }
                
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_CREATE_ORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {
                foreach (var item in Result.NewAddressIds)
                {
                    (new CUST_ModelInterface(UserContext)).DeleteCustomerIdentity(item);
                }
            }
        }



    }
}
