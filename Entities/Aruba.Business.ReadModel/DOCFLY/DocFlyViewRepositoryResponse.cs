using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse); 
    public class ExtFields
    {
    }

    public class Child
    {
        public bool archived { get; set; }
        public bool ownerFolder { get; set; }
        public bool active { get; set; }
        public string nodeRef { get; set; }
        public string title { get; set; }
        public string typeNamespace { get; set; }
        public string typeLocalName { get; set; }
        public string date { get; set; }
        public string creator { get; set; }
        public string state { get; set; }
        public int size { get; set; }
        public int limit { get; set; }
        public int docsCount { get; set; }
        public string archivedDate { get; set; }
        public string @object { get; set; }
        public string canale { get; set; }
        public ExtFields extFields { get; set; }
        public bool pda { get; set; }
        public bool pec { get; set; }
        public bool finalPda { get; set; }
        public bool pluginFolder { get; set; }
        public string humanSize { get; set; }
        public bool waitingForIndex { get; set; }
        public bool waitingForUpload { get; set; }
        public bool ipdv { get; set; }
        public bool updatePda { get; set; }
        public string id { get; set; }
    }

    public class NodeProperties
    {
        public bool archived { get; set; }
        public bool ownerFolder { get; set; }
        public bool active { get; set; }
        public string nodeRef { get; set; }
        public string title { get; set; }
        public string typeNamespace { get; set; }
        public string typeLocalName { get; set; }
        public string date { get; set; }
        public string creator { get; set; }
        public string state { get; set; }
        public int size { get; set; }
        public int limit { get; set; }
        public int docsCount { get; set; }
        public string archivedDate { get; set; }
        public string @object { get; set; }
        public ExtFields extFields { get; set; }
        public bool pda { get; set; }
        public bool pec { get; set; }
        public bool finalPda { get; set; }
        public bool pluginFolder { get; set; }
        public string humanSize { get; set; }
        public bool waitingForIndex { get; set; }
        public bool waitingForUpload { get; set; }
        public bool ipdv { get; set; }
        public bool updatePda { get; set; }
        public string id { get; set; }
    }

    public class SedeLegale
    {
        public string indirizzo { get; set; }
        public string cap { get; set; }
        public string comune { get; set; }
        public string provincia { get; set; }
        public string stato { get; set; }
    }

    public class ArchiveInfo
    {
        public string userName { get; set; }
        public bool disableAccount { get; set; }
        public bool enabled { get; set; }
        public bool toReset { get; set; }
        public string expiration { get; set; }
        public int diskSpace { get; set; }
        public int subUsersNumber { get; set; }
        public int subUsersLimit { get; set; }
        public int ownerFoldersNumber { get; set; }
        public int ownerFoldersCreated { get; set; }
        public int subClassesNumber { get; set; }
        public int subClassesLimit { get; set; }
        public int autoUpgrade { get; set; }
        public int diskUsed { get; set; }
        public string ownerName { get; set; }
        public string ragioneSociale { get; set; }
        public string partitaIva { get; set; }
        public string codiceFiscale { get; set; }
        public SedeLegale sedeLegale { get; set; }
        public string ammnSistNome { get; set; }
        public string ammnSistCognome { get; set; }
        public string ammnSistTelefono { get; set; }
        public string ammnSistEmail { get; set; }
        public string ammnSistPec { get; set; }
        public string ammnSistCf { get; set; }
        public string ammnSistSesso { get; set; }
        public string ammnSistDataNascita { get; set; }
        public string ammnSistComuneNascita { get; set; }
        public string ammnSistProvinciaNascita { get; set; }
        public string ammnSistStatoNascita { get; set; }
        public string ammnSistIndirizzoResidenza { get; set; }
        public string ammnSistComuneResidenza { get; set; }
        public string ammnSistProvinciaResidenza { get; set; }
        public string ammnSistStatoResidenza { get; set; }
        public string ammnSistCapResidenza { get; set; }
        public string respConsNome { get; set; }
        public string respConsCognome { get; set; }
        public string respConsTelefono { get; set; }
        public string respConsEmail { get; set; }
        public string respConsPec { get; set; }
        public string respConsCf { get; set; }
        public string respConsSesso { get; set; }
        public string respConsDataNascita { get; set; }
        public string respConsComuneNascita { get; set; }
        public string respConsProvinciaNascita { get; set; }
        public string respConsStatoNascita { get; set; }
        public string respConsIndirizzoResidenza { get; set; }
        public string respConsComuneResidenza { get; set; }
        public string respConsProvinciaResidenza { get; set; }
        public string respConsStatoResidenza { get; set; }
        public string respConsCapResidenza { get; set; }
        public bool hasPlugins { get; set; }
        public bool pubblicaAmministrazione { get; set; }
        public List<object> arcTypes { get; set; }
        public int statoUtente { get; set; }
        public bool inizializzaArchivio { get; set; }
        public bool inviaEmailCredenziali { get; set; }
        public bool creaLdap { get; set; }
        public bool ignoreCase { get; set; }
        public bool changePassword { get; set; }
        public string userStatus { get; set; }
        public string userStatusClass { get; set; }
        public string name { get; set; }
        public ArchiveInfo archiveInfo { get; set; }
        public List<SubClassesList> subClassesList { get; set; }
        public string nodeID { get; set; }
        public bool active { get; set; }
        public string state { get; set; }
        public string producer { get; set; }
        public string producerUsername { get; set; }
        public int remainingSubClasses { get; set; }
        public Referente referente { get; set; }
        public string nodeRef { get; set; }
        public bool withAPI { get; set; }
        public string archiveType { get; set; }
    }

    public class SubClassesList
    {
        public string archive { get; set; }
        public string name { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public bool enabled { get; set; }
        public bool assigned { get; set; }
        public bool verifyEnabled { get; set; }
        public bool signEnabled { get; set; }
        public List<string> filesEnabled { get; set; }
        public string originalClassName { get; set; }
        public bool enabledRo { get; set; }
    }

    public class Referente
    {
        public string nome { get; set; }
        public string cognome { get; set; }
        public string codiceFiscale { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }
        public string pec { get; set; }
        public string sesso { get; set; }
        public string dataNascita { get; set; }
        public string comuneNascita { get; set; }
        public string provinciaNascita { get; set; }
        public string statoNascita { get; set; }
        public string indirizzoResidenza { get; set; }
        public string capResidenza { get; set; }
        public string comuneResidenza { get; set; }
        public string provinciaResidenza { get; set; }
        public string statoResidenza { get; set; }
        public string stato { get; set; }
        public string indirizzo { get; set; }
        public string cap { get; set; }
        public string comune { get; set; }
        public string provincia { get; set; }
    }

    public class Data
    {
        public long timestamp { get; set; }
        public bool hasMoreItems { get; set; }
        public int pageNum { get; set; }
        public int numberOfElements { get; set; }
        public int numberOfPages { get; set; }
        public int pageSize { get; set; }
        public List<Child> children { get; set; }
        public NodeProperties nodeProperties { get; set; }
        public ArchiveInfo archiveInfo { get; set; }
        public bool finalPda { get; set; }
        public bool pda { get; set; }
        public bool pec { get; set; }
    }

    public class DocFlyViewRepositoryResponse
    {
        public Data data { get; set; }
        public string status { get; set; }
    }


}
