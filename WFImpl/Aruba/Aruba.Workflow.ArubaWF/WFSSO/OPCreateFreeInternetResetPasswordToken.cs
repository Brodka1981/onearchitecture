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
using Aruba.Business.DTO;
using Aruba.ServiceReferences.CerberoSecService;
using System.Net.Http;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreateFreeInternetResetPasswordToken : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateFreeInternetResetPasswordToken(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                //example
                //nomecasella=pippi2@aruba.it&datacreazione=201510091039
                //4Lj9r92b6FJdjOUyBcEGE1buInZzkU4BcgA+E8ijU1HXaafizxKMihD7l0IInGieOt6lz4hpexQ=                           

                //Check if parameter passed is correct
                var mailboxName = Parameter.AdditionalParameters.FirstOrDefault(p => p.Name == "email");
                if (mailboxName != null)
                {
                    //Check if mail exists
                    var technoCustreadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                    var mailbox = technoCustreadModelInterface.GetMailBoxInfo(mailboxName.Value);
                    if (mailbox == null)
                    {
                        throw new WorkflowOperationException(MessageCodesCustomer.ERR_MAILBOX_CREATE_RESETPSW_TOKEN_MAILBOX_NOT_EXISTS.AddPar(mailboxName.Value));
                    }

                    //Check, in case of Customer request, if the is the owner of mail
                    if (UserContext.SubjectType == Interfaces.Common.SubjectType.Customer)
                    {                        
                        if (UserContext.IDLoginTechnorail != mailbox.LoginId)
                        {
                            throw new WorkflowOperationException(MessageCodesCustomer.ERR_MAILBOX_CREATE_RESETPSW_TOKEN_IDLOGIN_NOTAUTHORIZED.AddPar(UserContext.IDLoginTechnorail, mailboxName.Value));
                        }
                    }

                    //Create token
                    string creationDateString = DateTime.Now.ToString("yyyyMMddHHmm");
                    string tokenClear = string.Format("nomecasella={0}&datacreazione={1}", mailboxName.Value, creationDateString);
                    
                    //Crypt token
                    string cryptKey = ConfigurationManager.AppSettings.Get("FreeMailResetPassword.EncryptKey").ToStringEx("25heEt%/yrwG3$r_");
                    var encryptor = new TripleDESCryptoExtensions(cryptKey);
                    string tokenCrypted = encryptor.Encrypt(tokenClear);
                    Result = tokenCrypted;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_MAILBOX_CREATE_RESETPSW_TOKEN_EMAIL_NOT_PASSED);
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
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
