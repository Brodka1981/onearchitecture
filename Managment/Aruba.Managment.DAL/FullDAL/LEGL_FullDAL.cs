using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Managment.DAL.Contexts;
using Aruba.Business.Entities;
using System.Data.Entity.Core.Objects;

namespace Aruba.Managment.DAL.FullDAL
{
    public partial class FullDAL
    {

        public void AddProductContract(ProductContractEntity productContractEntity)
        {
            managementModel.InsertProductContract(
                productContractEntity.ContractCode,
                productContractEntity.CompanyID,
                productContractEntity.Version,
                productContractEntity.CreatedOnUtc,
                productContractEntity.CreatedBy,
                productContractEntity.ProductFamilyID,
                productContractEntity.ProductID,
                productContractEntity.ArticleID,
                productContractEntity.RelativeIndex,
                productContractEntity.IsMandatory,
                productContractEntity.IsPreselected,
                productContractEntity.IsLinkOnly,
                productContractEntity.AvailableOptions
                );
        }

        public void AddWorkflowContract(WorkflowContractEntity workflowContractEntity)
        {
            managementModel.InsertWorkflowContract(
                workflowContractEntity.ContractCode,
                workflowContractEntity.CompanyID,
                workflowContractEntity.Version,
                workflowContractEntity.CreatedOnUtc,
                workflowContractEntity.CreatedBy,
                workflowContractEntity.WorkflowID,
                workflowContractEntity.StepID,
                workflowContractEntity.RelativeIndex,
                workflowContractEntity.IsMandatory,
                workflowContractEntity.IsPreselected,
                workflowContractEntity.IsLinkOnly,
                workflowContractEntity.AvailableOptions
                );
        }

        public void AddContractContent(ContractContentEntity contractContent)
        {

            managementModel.InsertContractContent(
                contractContent.ContractCode,
                contractContent.CompanyID,
                contractContent.Version,
                contractContent.LanguageId,
                contractContent.Text,
                contractContent.DownloadUrl,
                contractContent.IsoCode);
        }

        public void UpdateContractSignature(ContractSignatureEntity contractSignature)
        {
            managementModel.UpdateContractSignature(
                contractSignature.ContractSignatureID,
                contractSignature.ContractCode,
                contractSignature.CompanyID,
                contractSignature.Version,
                contractSignature.CustomerID,
                contractSignature.SignedOnUtc,
                contractSignature.IsSigned,
                contractSignature.SignatureIPAddress,
                contractSignature.SignatureContent,
                contractSignature.ModifiedOnUtc,
                contractSignature.ModifiedBy,
                contractSignature.WorkflowID,
                contractSignature.StepID,
                contractSignature.ProductFamilyID,
                contractSignature.ProductID,
                contractSignature.ArticleID,
                contractSignature.OrderID);
        }

        public int AddContractSignature(ContractSignatureEntity contractSignature)
        {
            var contractSignatureID = new ObjectParameter("ContractSignatureID", typeof(int));
            managementModel.InsertContractSignature(
                contractSignature.ContractCode,
                contractSignature.CompanyID,
                contractSignature.Version,
                contractSignature.CustomerID,
                contractSignature.SignedOnUtc,
                contractSignature.IsSigned,
                contractSignature.SignatureIPAddress,
                contractSignature.SignatureContent,
                contractSignature.CreatedOnUtc,
                contractSignature.CreatedBy,
                contractSignature.WorkflowID,
                contractSignature.StepID,
                contractSignature.ProductFamilyID,
                contractSignature.ProductID,
                contractSignature.ArticleID,
                contractSignature.OrderID,
                contractSignatureID);
            return (int)contractSignatureID.Value;
        }

        public void DeleteContractSignature(ContractSignatureEntity contractSignature)
        {
            managementModel.DeleteContractSignature(
                contractSignature.ContractSignatureID,
                contractSignature.ContractCode,
                contractSignature.CompanyID,
                contractSignature.Version,
                contractSignature.CustomerID);
        }

    }
}
