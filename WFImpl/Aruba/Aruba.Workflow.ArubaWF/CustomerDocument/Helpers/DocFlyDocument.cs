using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    class DocFlyDocument
    {
        public DocFlyPackageMetadata DocFlyPackageMetadata { get; private set; }

        public string PdaId { get; private set; }
        public void Create(ReadModel.CustomerDocumentForConservationContainer customerDocumentContainer)
        {
            PdaId = GetPdaId(customerDocumentContainer.CustomerDocument.PdaId);
            DocFlyPackageMetadata = new DocFlyPackageMetadata(GetPdvId(customerDocumentContainer.CustomerDocument.PdvId));
            foreach (var file in customerDocumentContainer.Files)
            {
                var fileMetadata = GetDocFlyPackageFile(customerDocumentContainer.CustomerDocument, customerDocumentContainer.CustomerInfo, file);
                DocFlyPackageMetadata.Files.Add(fileMetadata);

            }
        }
        public byte[] Serialize()
        {           
            byte[] documentXml;
            using (var ms = new MemoryStream())
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DocFlyPackageMetadata));
                serializer.Serialize(ms, DocFlyPackageMetadata);
                documentXml = ms.ToArray();
            }
            return documentXml;
        }

        private string GetPdvId(string pdvId)
        {
            return !string.IsNullOrEmpty(pdvId) ? pdvId : $"PDV_{DateTime.UtcNow.ToString("dd_MM_yyyy_HH_mm_ss")}_{Guid.NewGuid()}";
        }

        private string GetPdaId(string pdaId)
        {
            return !string.IsNullOrEmpty(pdaId) ? pdaId : $"PDA_{DateTime.UtcNow.ToString("dd_MM_yyyy")}_{Guid.NewGuid()}"; ;
        }



        private DocFlyPackageFile GetDocFlyPackageFile(ReadModel.CustomerDocumentForConservation customerDocument, ReadModel.CustomerInfoContactData customerInfoContactData, ReadModel.CustomerDocumentFileInternal file)
        {
            DocFlyPackageFile docFlyPackageFile = new DocFlyPackageFile();

            var fileParts = file.RepositoryFileName.Split(new char[] { '.' });            

            docFlyPackageFile.MimeType = GetMimeType(fileParts[1].ToLower());
            docFlyPackageFile.Filename = file.RepositoryFileName;
            docFlyPackageFile.DocId = fileParts[0];
            docFlyPackageFile.ClosingDate = DateTime.UtcNow.ToString("yyyy-MM-dd'T'hh:mm:ss");
            docFlyPackageFile.Hash = new DocFlyPackageFileHash(HashProvider.GenerateSHA256Hash(file.Content.GetClearValue()));
            docFlyPackageFile.Metadata = new DocFlyPackageFileMetadata();
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.doc", "oggettodocumento"));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "tipoDocumento", GetDocumentTypeName(customerDocument.DocumentType)));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "numeroDocumento", customerDocument.Number.GetClearTextValue()));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "dataScadenzaDocumento", customerDocument.ExpiringDate?.ToString("yyyy-MM-dd'T'hh:mm:ss")));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "modalita_di_formazione", "b"));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "tipologia_di_flusso", "In entrata"));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "tipo_registro", "nessuno"));
            docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.storedExt", "data_di_registrazione", DateTime.UtcNow.ToString("yyyy-MM-dd'T'hh:mm:ss")));

            docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyPackageFileComplexMetadata("conservazione.nostoredExt", "ruolo_mittente", "conservazione.soggetti", "ruolo_mittente",
                new List<DocFlyPackageFileSingleMetadata>()
                {
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denufficio"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "tiposoggetto", GetCustomerType(customerInfoContactData.SubjectLegalTypeID)),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "nome", GetFirstNameForIndividualType(customerInfoContactData)),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "cognome", GetLastNameForIndividualType(customerInfoContactData)),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "indriferimento"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denorganizzazione", GetOrganizationName(customerInfoContactData)),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "piva"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneipa"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneaoo"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneuor"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denamministrazione")
                }));

            docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyPackageFileComplexMetadata("conservazione.doc", "destinatario", "conservazione.soggetti", "soggetto", 
                new List<DocFlyPackageFileSingleMetadata>()
                {
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "cognome", customerDocument.Surname.GetClearTextValue() ?? "NA"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denominazione"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "nome", customerDocument.Name.GetClearTextValue() ?? "NA"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "partitaiva"),
                }));

            docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyPackageFileComplexMetadata("conservazione.doc", "soggettoproduttore", "conservazione.soggetti", "soggetto",
                new List<DocFlyPackageFileSingleMetadata>()
                {
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "cognome"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denominazione"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "nome"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "partitaiva"),
                }));

            docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyPackageFileComplexMetadata("conservazione.nostoredExt", "ruolo_soggeffregistrazione", "conservazione.soggetti", "ruolo_soggeffregistrazione",
                new List<DocFlyPackageFileSingleMetadata>()
                {
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "tiposoggetto", "PG"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "cognome"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "nome"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "indriferimento"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denorganizzazione", "Aruba S.p.A."),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "piva"),
                    new DocFlyPackageFileSingleMetadata("conservazione.soggetti", "denufficio")                    
                }));

            docFlyPackageFile.Metadata.Extended.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.doc", "pid"));
            docFlyPackageFile.Metadata.Extended.SingleMetadatas.Add(new DocFlyPackageFileSingleMetadata("conservazione.nostoredExt", "externalCode", customerDocument.Username));

            return docFlyPackageFile;

        }

        private string GetDocumentTypeName(ReadModel.Enums.CustomerDocumentType customerDocumentType)
        {
            switch (customerDocumentType)
            {
                case ReadModel.Enums.CustomerDocumentType.IdentityCard:
                    return "Carta d’identità";
                case ReadModel.Enums.CustomerDocumentType.Passport:
                    return "Passaporto";
                case ReadModel.Enums.CustomerDocumentType.DrivingLicense:
                    return "Patente di guida";
                default:
                    throw new InvalidCastException("Not supported document type");
            }
        }

        private string GetMimeType(string extension)
        {
            switch (extension)
            {
                case "jpg":
                case "jpeg":
                    return "image/jpeg";                    
                case "bmp":
                    return "image/bmp";                    
                case "png":
                    return "image/png";
                case "pdf":
                    return "application/pdf";
                default:
                    throw new InvalidCastException("Not supported mime type");
            }
        }

        private string GetCustomerType(int? subjectTypeId)
        {
            switch (subjectTypeId)
            {
                case (int)ReadModel.Enums.SubjectLegalType.Individual:
                    return "PF";
                default:
                    return "PG";
            }        
        }

        private string GetFirstNameForIndividualType(ReadModel.CustomerInfoContactData customerInfoContactData)
        {
            switch (customerInfoContactData.SubjectLegalTypeID)
            {
                case (int)ReadModel.Enums.SubjectLegalType.Individual:
                    return customerInfoContactData.FirstName;
                default:
                    return string.Empty;
            }            
        }

        private string GetLastNameForIndividualType(ReadModel.CustomerInfoContactData customerInfoContactData)
        {
            switch (customerInfoContactData.SubjectLegalTypeID)
            {
                case (int)ReadModel.Enums.SubjectLegalType.Individual:
                    return customerInfoContactData.LastName;
                default:
                    return string.Empty;
            }
        }

        private string GetOrganizationName(ReadModel.CustomerInfoContactData customerInfoContactData)
        {
            switch (customerInfoContactData.SubjectLegalTypeID)
            {
                case (int)ReadModel.Enums.SubjectLegalType.Individual:
                    return string.Empty;                    
                default:
                    return customerInfoContactData.BusinessName;
            }
        }
    }
}
