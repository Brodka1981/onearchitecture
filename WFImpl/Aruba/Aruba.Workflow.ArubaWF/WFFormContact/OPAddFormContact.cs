using Aruba.Business.ReadModel.Enums;
using Askme = Aruba.Interfaces.Askme;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Askme;
using Aruba.Business.ReadModel;
using Aruba.ServiceReferences;

namespace Aruba.Workflow.ArubaWF.WFFormContact
{
    public class OPAddFormContact : OperationBase<DTO.PostFormContactRequest, PostFormContactResponse, NullWorkflowOperationValidator<DTO.PostFormContactRequest>>
    {
       
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAddFormContact(DTO.PostFormContactRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var custModelInterface = new CUST_ModelInterface(UserContext);

                if (string.IsNullOrWhiteSpace(Parameter.FormContact.IPAddress))
                {
                    Parameter.FormContact.IPAddress = ClientIP;
                }
                
                var contactId = custModelInterface.AddFormContact(Parameter.FormContact);

                if(contactId>0 && Parameter.GdprParameters != null)
                {
                    var leglModelInterface = new LEGL_ModelInterface(UserContext);

                    leglModelInterface.SetGDPRContractsConsensus(new DTO.SetGDPRContractsConsensusRequest()
                    {
                        IPAddress = ClientIP,
                        Operator = UserContext.UserName,
                        ReferenceId = contactId,
                        ReferenceType = DTO.Enums.GdprContractsConsensusReferenceType.FormContacts,
                        ServiceCode = Parameter.FormContact.FormTypeCode,
                        Details = Parameter.GdprParameters.GdprContractSignatures.Select(s => new DTO.GdprContractsConsensusDetail() {
                            ChannelType = s.ChannelType,
                            Consensus = s.IsSigned,
                            ContractId = s.ContractId
                        }).ToList()
                    });                    
                }

                Result = new PostFormContactResponse() { ContactId = contactId };

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesFormContacts.ERR_ADD_FORM_CONTACT_FAILED, e);
            }
        }

        public override void Reverse()
        {
        }        
    }
}