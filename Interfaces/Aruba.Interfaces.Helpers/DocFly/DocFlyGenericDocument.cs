using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Helpers
{
    public class DocFlyGenericDocument
    {
        public DocFlyGenericPackageMetadata DocFlyPackageMetadata { get; private set; }

        public string PdaId { get; private set; }
        public void Create(DocFlyGenericDocumentConfiguration configuration)
        {
            PdaId = GetPdaId();
            DocFlyPackageMetadata = new DocFlyGenericPackageMetadata(GetPdvId(), configuration.DocumentClass);            
            var filesMetadata = GetDocFlyPackageFile(configuration);
            DocFlyPackageMetadata.Files.AddRange(filesMetadata);            
        }
        public void Create(DocFlyGenericDocumentConfiguration configuration, string pdaId, string pdvId)
        {
            PdaId = pdaId;
            DocFlyPackageMetadata = new DocFlyGenericPackageMetadata(pdvId, configuration.DocumentClass);
            var filesMetadata = GetDocFlyPackageFile(configuration);
            DocFlyPackageMetadata.Files.AddRange(filesMetadata);
        }
        public byte[] Serialize()
        {           
            byte[] documentXml;
            using (var ms = new MemoryStream())
            {
                XmlSerializer serializer = new XmlSerializer(typeof(DocFlyGenericPackageMetadata));
                serializer.Serialize(ms, DocFlyPackageMetadata);
                documentXml = ms.ToArray();
            }
            return documentXml;
        }

        private string GetPdvId()
        {
            return $"PDV_{DateTime.UtcNow.ToString("dd_MM_yyyy_HH_mm_ss")}_{Guid.NewGuid()}";
        }

        private string GetPdaId()
        {
            return $"PDA_{DateTime.UtcNow.ToString("dd_MM_yyyy")}_{Guid.NewGuid()}";
        }



        private List<DocFlyGenericPackageFile> GetDocFlyPackageFile(DocFlyGenericDocumentConfiguration configuration)
        {
            var result = new List<DocFlyGenericPackageFile>();

            foreach (var file in configuration.Files)
            {
                DocFlyGenericPackageFile docFlyPackageFile = new DocFlyGenericPackageFile();

                docFlyPackageFile.MimeType = GetMimeType(Path.GetExtension(file.FileName));
                docFlyPackageFile.Filename = file.FileName;
                docFlyPackageFile.DocId = string.Format( "{0}_{1}", Path.GetFileNameWithoutExtension(file.FileName), Guid.NewGuid()); 
                docFlyPackageFile.ClosingDate = DateTime.UtcNow.ToString("yyyy-MM-dd'T'hh:mm:ss");
                docFlyPackageFile.Hash = new DocFlyGenericPackageFileHash(HashProvider.GenerateSHA256Hash(file.FileContent));
                docFlyPackageFile.Metadata = new DocFlyGenericPackageFileMetadata();
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.doc", "oggettodocumento"));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "tipoDocumento", configuration.DocumentType));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "numeroDocumento", configuration.DocumentNumber));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "dataScadenzaDocumento", configuration.DocumentExpireDate?.ToString("yyyy-MM-dd'T'hh:mm:ss")));

                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "modalita_di_formazione", "b"));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "tipologia_di_flusso", "In entrata"));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "tipo_registro", "nessuno"));
                docFlyPackageFile.Metadata.Mandatory.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.storedExt", "data_di_registrazione", DateTime.UtcNow.ToString("yyyy-MM-dd'T'hh:mm:ss")));

                docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyGenericPackageFileComplexMetadata("conservazione.nostoredExt", "ruolo_mittente", "conservazione.soggetti", "ruolo_mittente",
                    new List<DocFlyGenericPackageFileSingleMetadata>()
                    {                                                
                        //new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "partitaiva", string.IsNullOrWhiteSpace(configuration.VatNumber) ? "NA" : configuration.VatNumber),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denufficio"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "tiposoggetto", GetCustomerType(configuration)),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "nome", GetFirstNameForIndividualType(configuration)),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "cognome", GetLastNameForIndividualType(configuration)),                        
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "indriferimento"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denorganizzazione", GetOrganizationName(configuration)),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "piva"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneipa"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneaoo"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denamministrazioneuor"),
                        new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denamministrazione")
                    }));

                docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyGenericPackageFileComplexMetadata("conservazione.doc", "destinatario", "conservazione.soggetti", "soggetto",
                new List<DocFlyGenericPackageFileSingleMetadata>()
                {
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "cognome", string.IsNullOrWhiteSpace(GetLastNameForIndividualType(configuration)) ? "NA" : GetLastNameForIndividualType(configuration)),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denominazione"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "nome", string.IsNullOrWhiteSpace(GetFirstNameForIndividualType(configuration)) ? "NA" : GetFirstNameForIndividualType(configuration)),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "partitaiva"),
                }));

                docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyGenericPackageFileComplexMetadata("conservazione.doc", "soggettoproduttore", "conservazione.soggetti", "soggetto",
                    new List<DocFlyGenericPackageFileSingleMetadata>()
                    {
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "cognome"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denominazione"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "nome"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "partitaiva"),
                    }));

                docFlyPackageFile.Metadata.Mandatory.ComplexMetadatas.Add(new DocFlyGenericPackageFileComplexMetadata("conservazione.nostoredExt", "ruolo_soggeffregistrazione", "conservazione.soggetti", "ruolo_soggeffregistrazione",
                new List<DocFlyGenericPackageFileSingleMetadata>()
                {
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "tiposoggetto", "PG"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "cognome"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "nome"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "codicefiscale"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "indriferimento"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denorganizzazione", "Aruba S.p.A."),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "piva"),
                    new DocFlyGenericPackageFileSingleMetadata("conservazione.soggetti", "denufficio")
                }));

                docFlyPackageFile.Metadata.Extended.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.doc", "pid"));
                docFlyPackageFile.Metadata.Extended.SingleMetadatas.Add(new DocFlyGenericPackageFileSingleMetadata("conservazione.nostoredExt", "externalCode", configuration.UserName));
                result.Add(docFlyPackageFile);
            }

            return result;

        }        

        private string GetMimeType(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new InvalidCastException("extension null");
            }

            switch (extension.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";                    
                case ".bmp":
                    return "image/bmp";                    
                case ".png":
                    return "image/png";
                case ".pdf":
                    return "application/pdf";
                default:
                    throw new InvalidCastException("Not supported mime type");
            }
        }

        private string GetCustomerType(DocFlyGenericDocumentConfiguration configuration)
        {
            if (configuration.PersonType == DocFlyGenericDocumentConfigurationPersonType.Individual)
            {
                return "PF";
            }
            else
            {
                return "PG";
            }
        }

        private string GetFirstNameForIndividualType(DocFlyGenericDocumentConfiguration configuration)
        {
            if (configuration.PersonType == DocFlyGenericDocumentConfigurationPersonType.Individual)
            {
                return configuration.FirstName;
            }
            else { 
                return string.Empty;
            }
        }

        private string GetLastNameForIndividualType(DocFlyGenericDocumentConfiguration configuration)
        {
            if (configuration.PersonType == DocFlyGenericDocumentConfigurationPersonType.Individual)
            {
                return configuration.LastName;
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetOrganizationName(DocFlyGenericDocumentConfiguration configuration)
        {
            if (configuration.PersonType == DocFlyGenericDocumentConfigurationPersonType.LegalPerson)
            {
                if (!string.IsNullOrWhiteSpace(configuration.BusinessName))
                {
                    return configuration.BusinessName;
                }
                else
                {
                    return string.Format("{0} {1}", configuration.FirstName, configuration.LastName);
                }
                
            }
            else
            {
                return string.Empty;
            }
        }
    }

    public class DocFlyGenericDocumentConfiguration
    {
        public string DocumentClass { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime? DocumentExpireDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string BusinessName { get; set; }
        public string UserName { get; set; }    
        public DocFlyGenericDocumentConfigurationPersonType PersonType { get; set; }
        public List<DocFlyGenericDocumentFile> Files { get; set; }
    }

    public class DocFlyGenericDocumentFile
    {
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
    }

    public enum DocFlyGenericDocumentConfigurationPersonType
    {
        Individual,
        LegalPerson
    }
}
