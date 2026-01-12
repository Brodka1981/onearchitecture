using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Technorail.DAL;

using ReadModels = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Model
{
    public class TECHNO_CUST_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        public TECHNO_CUST_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void AddOrUpdateVatNumberVIESValidationLog(ValidationVatNumberVIES validationVatNumberVIES)
        {
            string defaultOperator = "Anonimous";

            var nRetryOut = new ObjectParameter("NRetry", typeof(int));
            dal.ArubaTechnorailContext.USP_Insert_VIESValidation(
                validationVatNumberVIES.CountryCode,
                validationVatNumberVIES.VatNumber,
                string.Format("Forced by {0}", validationVatNumberVIES.Operator),
                (int)validationVatNumberVIES.State,
                string.IsNullOrWhiteSpace(validationVatNumberVIES.Operator) ? defaultOperator : validationVatNumberVIES.Operator,  
                nRetryOut);            
        }

        public TransationResult UpdateCity(ModifiedCityTechnorail modifiedCity)
        {
            var outputReturnParameter = new System.Data.Entity.Core.Objects.ObjectParameter("Return", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("DescErrore", typeof(string));

            dal.ArubaTechnorailContext.USP_AggiornaComune_ITA(
                modifiedCity.Username,
                modifiedCity.IDComuni, 
                modifiedCity.IDProvince, 
                modifiedCity.IDRegione, 
                null, //IDRipartizione
                null, //NomeComune
                modifiedCity.IstatCode, 
                modifiedCity.CodiceCatastaleNew, 
                modifiedCity.CAP, 
                modifiedCity.Prefix, 
                modifiedCity.IsSuppressed, 
                null, //IDAllineaComuniProvinceISTAT_Log
                outputReturnParameter,
               outputDescParameter);

            return new TransationResult { ReturnValue = (int)outputReturnParameter.Value, DescErrore = outputDescParameter.Value.ToString() };
        }

        public TransationResult CreateCity(NewCityTechnorail newCity)
        {
            var outputCityIdParameter = new System.Data.Entity.Core.Objects.ObjectParameter("Return", typeof(int));
            var outputDescParameter = new System.Data.Entity.Core.Objects.ObjectParameter("DescErrore", typeof(string));

            dal.ArubaTechnorailContext.USP_InserisciComune_ITA(
                newCity.Username, 
                newCity.ProvinceId, 
                newCity.IDRegione, 
                null, //IDRipartizione
                newCity.Name, 
                newCity.IstatCode, 
                newCity.CodiceCatastale, 
                newCity.CAP, 
                newCity.Prefix, 
                newCity.IsSuppressed, 
                null, //IDAllineaComuniProvinceISTAT_Log
                outputCityIdParameter,
                outputDescParameter);

            return new TransationResult { DescErrore = outputDescParameter.Value.ToString(), ReturnValue = (int)outputCityIdParameter.Value };
        }

        private string AddInfosToNote(string methodDescr, string note, string operatorName)
        {
            string r = string.Empty;
            r += string.Format("=== {0} === {1} === {2} ===",
                methodDescr,
                DateTime.Now.ToString("ddd dd-MM-yyyy HH:mm:ss"),
                operatorName) +
                Environment.NewLine +
                note;
            return r;
        }

        public int CreateServiceNote(int serviceID, string serviceType, string noteType, string note, string operatorName)
        {
            var returnValue = new ObjectParameter("result", typeof(int));
            dal.ArubaTechnorailContext.USP_CreateUserServiceNote(
                serviceID,
                serviceType,
                noteType,
                AddInfosToNote("Note creation", note, operatorName),
                returnValue);
            return Convert.ToInt32(returnValue.Value);
        }

        public bool DeleteServiceNote(int serviceNoteID, string textToAppend, string operatorName)
        {
            var returnValue = new ObjectParameter("result", typeof(int));
            dal.ArubaTechnorailContext.USP_DeleteUserServiceNote(
                serviceNoteID,
                AddInfosToNote("Note deletion", textToAppend, operatorName),
                returnValue);
            return Convert.ToInt32(returnValue.Value) != 0;
        }

        public bool UpdateServiceNote(int serviceNoteID, string textToAppend, string operatorName)
        {
            var returnValue = new ObjectParameter("result", typeof(int));
            dal.ArubaTechnorailContext.USP_UpdateUserServiceNote(
                serviceNoteID,
                AddInfosToNote("Note updating", textToAppend, operatorName),
                returnValue);
            return Convert.ToInt32(returnValue.Value) != 0;
        }

        public void RemoveDisconoscimentoQueueItem(int CustomerDisconoscimentoQueueItemId)
        {            
            dal.ArubaTechnorailContext.USP_Anagrafica_RemoveDisconoscimentoQueueItem(CustomerDisconoscimentoQueueItemId);            
        }

        public void SetDisconoscimentoNotificationSent(int oldCustomerLogId, bool notificationSent)
        {
            dal.ArubaTechnorailContext.USP_Anagrafica_SetDisconoscimentoNotificaInviata(oldCustomerLogId, notificationSent);
        }

        public void InsertAnagraficaDisconoscimentoRegistry(int customerId, Guid guidChange, string IPAddress, string login, string cellRemoved, string emailRemoved, string cellRestored, string emailRestored)
        {
            dal.ArubaTechnorailContext.USP_Anagrafica_InsertAnagraficaDisconoscimentoRegistro(guidChange,IPAddress,customerId,login, cellRemoved, emailRemoved, cellRestored, emailRestored);
        }
    }
}