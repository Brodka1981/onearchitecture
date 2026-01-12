using System;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.ESecurity.Common
{
    public class BusinessLayer
    {
        private readonly int IT_FISCALCODE_LENGTH;
        private readonly int IT_VAT_MIN_LENGTH;
        private readonly int IT_VAT_MAX_LENGTH;
        private readonly string IT_STATE_CODE;

        public BusinessLayer()
        {
            IT_STATE_CODE = "IT";
            IT_FISCALCODE_LENGTH = 16;
            IT_VAT_MIN_LENGTH = 11;
            IT_VAT_MAX_LENGTH = 13;
        }

        public SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            SubjectLegalType customerTypeID = SubjectLegalType.Unknown;

            bool hasName = !string.IsNullOrWhiteSpace(request.Name);                 //Anagrafica.Nome
            bool hasSurname = !string.IsNullOrWhiteSpace(request.Surname);           //AnagraficaDatiAggiuntivi.Cognome
            bool hasBusinessName = !string.IsNullOrWhiteSpace(request.Businessname); //Anagrafica.CognomeRs
            bool hasCF = !string.IsNullOrWhiteSpace(request.Fiscalcode);             //Anagrafica.CodiceFiscale
            bool hasVat = !string.IsNullOrWhiteSpace(request.Vat);                   //Anagrafica.PartitaIva
            bool hasState = !string.IsNullOrWhiteSpace(request.ResidenceState);
            bool IsItalian = hasState && request.ResidenceState.ToUpperInvariant().Equals(IT_STATE_CODE);
            bool correctCF = hasCF && request.Fiscalcode.Length.Equals(IT_FISCALCODE_LENGTH);

            // il valore di cf, qualora il profilo fosse una azienda, è o equivalente alla piva oppure rispetta le regole sintattiche delle piva
            bool cfIsVat = hasCF && (request.Fiscalcode.Length.Equals(IT_VAT_MIN_LENGTH) || request.Fiscalcode.Length.Equals(IT_VAT_MAX_LENGTH));

            if (IsItalian)
            {
                if (hasName && (hasSurname || hasBusinessName) && correctCF && !hasVat)
                {
                    customerTypeID = SubjectLegalType.Individual;
                }

                if (hasName && hasBusinessName && correctCF && hasVat)
                {
                    customerTypeID = hasSurname ? SubjectLegalType.IndividualBusiness : SubjectLegalType.Freelance;
                }

                if (!hasName && !hasSurname && hasBusinessName && hasVat)
                {
                    if(correctCF)
                        customerTypeID = SubjectLegalType.IndividualBusiness;

                    if (!hasCF || cfIsVat)
                        customerTypeID = SubjectLegalType.Company_Business;

                }
            }
            else if (hasState)
            {
                if (!hasVat)
                {
                    customerTypeID = SubjectLegalType.Individual;
                }
                else if (hasCF)
                {
                    customerTypeID = SubjectLegalType.Freelance;
                }
                else
                {
                    customerTypeID = SubjectLegalType.Company_Business;
                }
            }

            return customerTypeID;

        }

        public SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            switch (type)
            {
                case 0:
                    return SubjectLegalType.Other;
                case 1:
                    return SubjectLegalType.Individual;
                case 2:
                    return SubjectLegalType.Freelance;
                case 3:
                    return SubjectLegalType.Company_Business;
                case 4:
                    return SubjectLegalType.IndividualBusiness;
                default:
                    return SubjectLegalType.Unknown;
            }
        }
    }
}
