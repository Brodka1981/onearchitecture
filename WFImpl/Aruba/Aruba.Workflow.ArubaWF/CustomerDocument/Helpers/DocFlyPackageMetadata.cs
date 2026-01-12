using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Aruba.Workflow.ArubaWF.CustomerDocument
{
    [XmlRoot("PDV")]
    public class DocFlyPackageMetadata
    {
        [XmlElement(ElementName = "pdvid")]
        public string PdvId { get; set; }
        [XmlElement(ElementName = "docClass")]
        public DocFlyPackageDocClass DocClass { get; set; }
        [XmlArray(ElementName = "files"), XmlArrayItem(typeof(DocFlyPackageFile), ElementName = "file")]
        public List<DocFlyPackageFile> Files { get; set; }

        public DocFlyPackageMetadata()
        {
            DocClass = new DocFlyPackageDocClass();
            Files = new List<DocFlyPackageFile>();
        }
        
        public DocFlyPackageMetadata(string pdvId) : this()
        {
            PdvId = pdvId;                           
        }            
    }

    public class DocFlyPackageDocClass
    {
        [XmlAttribute("namespace")]
        public string Namespace { get; set; } = "conservazione.docExt";

        [XmlText]
        public string Value { get; set; } = "doc_connettivita";                
    }

    public class DocFlyPackageFile
    {
        [XmlElement(ElementName = "docid")]
        public string DocId { get; set; }
        [XmlElement(ElementName = "filename")]
        public string Filename { get; set; }
        [XmlElement(ElementName = "mimetype")]
        public string MimeType { get; set; }
        [XmlElement(ElementName = "closingDate")]
        public string ClosingDate { get; set; }
        [XmlElement(ElementName = "hash")]
        public DocFlyPackageFileHash Hash { get; set; }
        [XmlElement(ElementName = "metadata")]
        public DocFlyPackageFileMetadata Metadata { get; set; }

        public DocFlyPackageFile()
        {
        }       
    }

    public class DocFlyPackageFileHash
    {
        [XmlAttribute("algorithm")]
        public string Algorithm { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

        public DocFlyPackageFileHash()
        {
        }

        public DocFlyPackageFileHash(string value, string algorithm = "SHA-256")
        {
            Value = value;
            Algorithm = algorithm;
        }
    }

    public class DocFlyPackageFileMetadata
    {
        [XmlElement(ElementName = "mandatory")]
        public DocFlyPackageFileMetadataMandatory Mandatory { get; set; }

        [XmlElement(ElementName = "extrainfos")]
        public DocFlyPackageFileMetadataExtended Extended { get; set; }

        public DocFlyPackageFileMetadata()
        {
            Mandatory = new DocFlyPackageFileMetadataMandatory();
            Extended = new DocFlyPackageFileMetadataExtended();
        }       
    }

    public class DocFlyPackageFileMetadataMandatory
    {
        [XmlElement(ElementName = "singlemetadata")]
        public List<DocFlyPackageFileSingleMetadata> SingleMetadatas { get; set; }
        [XmlElement(ElementName = "complexmetadata")]
        public List<DocFlyPackageFileComplexMetadata> ComplexMetadatas { get; set; }

        public DocFlyPackageFileMetadataMandatory()
        {
            SingleMetadatas = new List<DocFlyPackageFileSingleMetadata>();
            ComplexMetadatas = new List<DocFlyPackageFileComplexMetadata>();
        }           
    }

    public class DocFlyPackageFileMetadataExtended
    {
        [XmlElement(ElementName = "singlemetadata")]
        public List<DocFlyPackageFileSingleMetadata> SingleMetadatas { get; set; }

        public DocFlyPackageFileMetadataExtended()
        {
            SingleMetadatas = new List<DocFlyPackageFileSingleMetadata>();
        }
    }

    public class DocFlyPackageFileSingleMetadata
    {
        [XmlElement(ElementName = "namespace")]
        public string Namespace { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

        public DocFlyPackageFileSingleMetadata()
        {
        }

        public DocFlyPackageFileSingleMetadata(string namespaceName, string name, string value = "")
        {
            Namespace = namespaceName;
            Name = name;
            Value = value;
        }
        
    }

    public class DocFlyPackageFileComplexMetadata
    {
        [XmlAttribute("namespace")]
        public string Namespace { get; set; }
        [XmlAttribute("name")]
        public string Name { get; set; }
        [XmlAttribute("namespaceNode")]
        public string NamespaceNode { get; set; }
        [XmlAttribute("nodeName")]
        public string NodeName { get; set; }
        [XmlElement(ElementName = "singlemetadata")]
        public List<DocFlyPackageFileSingleMetadata> Items { get; set; }

        public DocFlyPackageFileComplexMetadata()
        {
        }

        public DocFlyPackageFileComplexMetadata(string namespaceName, string name, string namespaceNode, string nodeName, List<DocFlyPackageFileSingleMetadata> items)
        {
            Namespace = namespaceName;
            Name = name;
            NamespaceNode = namespaceNode;
            NodeName = nodeName;
            Items = items;
        }
    }
    
}
