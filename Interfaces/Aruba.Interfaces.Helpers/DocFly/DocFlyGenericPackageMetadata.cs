using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Aruba.Interfaces.Helpers
{
    [XmlRoot("PDV")]
    public class DocFlyGenericPackageMetadata
    {
        [XmlElement(ElementName = "pdvid")]
        public string PdvId { get; set; }
        [XmlElement(ElementName = "docClass")]
        public DocFlyGenericPackageDocClass DocClass { get; set; }
        [XmlArray(ElementName = "files"), XmlArrayItem(typeof(DocFlyGenericPackageFile), ElementName = "file")]
        public List<DocFlyGenericPackageFile> Files { get; set; }

        public DocFlyGenericPackageMetadata()
        {            
            Files = new List<DocFlyGenericPackageFile>();
        }
        
        public DocFlyGenericPackageMetadata(string pdvId, string docClass) : this()
        {
            PdvId = pdvId;
            DocClass = new DocFlyGenericPackageDocClass() { Value = docClass };
        }            
    }

    public class DocFlyGenericPackageDocClass
    {
        [XmlAttribute("namespace")]
        public string Namespace { get; set; } = "conservazione.docExt";

        [XmlText]
        public string Value { get; set; }                
    }

    public class DocFlyGenericPackageFile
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
        public DocFlyGenericPackageFileHash Hash { get; set; }
        [XmlElement(ElementName = "metadata")]
        public DocFlyGenericPackageFileMetadata Metadata { get; set; }

        public DocFlyGenericPackageFile()
        {
        }       
    }

    public class DocFlyGenericPackageFileHash
    {
        [XmlAttribute("algorithm")]
        public string Algorithm { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

        public DocFlyGenericPackageFileHash()
        {
        }

        public DocFlyGenericPackageFileHash(string value, string algorithm = "SHA-256")
        {
            Value = value;
            Algorithm = algorithm;
        }
    }

    public class DocFlyGenericPackageFileMetadata
    {
        [XmlElement(ElementName = "mandatory")]
        public DocFlyGenericPackageFileMetadataMandatory Mandatory { get; set; }

        [XmlElement(ElementName = "extrainfos")]
        public DocFlyGenericPackageFileMetadataExtended Extended { get; set; }

        public DocFlyGenericPackageFileMetadata()
        {
            Mandatory = new DocFlyGenericPackageFileMetadataMandatory();
            Extended = new DocFlyGenericPackageFileMetadataExtended();
        }       
    }

    public class DocFlyGenericPackageFileMetadataMandatory
    {
        [XmlElement(ElementName = "singlemetadata")]
        public List<DocFlyGenericPackageFileSingleMetadata> SingleMetadatas { get; set; }
        [XmlElement(ElementName = "complexmetadata")]
        public List<DocFlyGenericPackageFileComplexMetadata> ComplexMetadatas { get; set; }

        public DocFlyGenericPackageFileMetadataMandatory()
        {
            SingleMetadatas = new List<DocFlyGenericPackageFileSingleMetadata>();
            ComplexMetadatas = new List<DocFlyGenericPackageFileComplexMetadata>();
        }           
    }

    public class DocFlyGenericPackageFileMetadataExtended
    {
        [XmlElement(ElementName = "singlemetadata")]
        public List<DocFlyGenericPackageFileSingleMetadata> SingleMetadatas { get; set; }

        public DocFlyGenericPackageFileMetadataExtended()
        {
            SingleMetadatas = new List<DocFlyGenericPackageFileSingleMetadata>();
        }
    }

    public class DocFlyGenericPackageFileSingleMetadata
    {
        [XmlElement(ElementName = "namespace")]
        public string Namespace { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

        public DocFlyGenericPackageFileSingleMetadata()
        {
        }

        public DocFlyGenericPackageFileSingleMetadata(string namespaceName, string name, string value = "")
        {
            Namespace = namespaceName;
            Name = name;
            Value = value;
        }
        
    }

    public class DocFlyGenericPackageFileComplexMetadata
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
        public List<DocFlyGenericPackageFileSingleMetadata> Items { get; set; }

        public DocFlyGenericPackageFileComplexMetadata()
        {
        }

        public DocFlyGenericPackageFileComplexMetadata(string namespaceName, string name, string namespaceNode, string nodeName, List<DocFlyGenericPackageFileSingleMetadata> items)
        {
            Namespace = namespaceName;
            Name = name;
            NamespaceNode = namespaceNode;
            NodeName = nodeName;
            Items = items;
        }
    }
    
}
