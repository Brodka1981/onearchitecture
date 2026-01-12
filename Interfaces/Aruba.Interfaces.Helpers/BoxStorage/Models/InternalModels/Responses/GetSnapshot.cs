using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetSnapshot
    {
        public Properties properties { get; set; }
        public string pool { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string snapshot_name { get; set; }
        public string dataset { get; set; }
        public string id { get; set; }
        public string createtxg { get; set; }

        public GetSnapshot() { }

        #region subClasses

        public class Acltype
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Casesensitivity
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Clones
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Compressratio
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Context
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Createtxg
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Creation
        {
            public Parsed parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Defcontext
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class DeferDestroy
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Devices
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Encryption
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Encryptionroot
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Exec
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Fscontext
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Guid
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Inconsistent
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Ivsetguid
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Keyguid
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Keystatus
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Logicalreferenced
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Mlslabel
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Name
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Nbmand
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Normalization
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Numclones
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Objsetid
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class OrgFreenasDescription
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        public class OrgTruenasManagedby
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        public class OrgZectlBootloader
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        public class Parsed
        {
            [JsonProperty("$date")]
            public object date { get; set; }
        }

        public class Primarycache
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Properties
        {
            public Clones clones { get; set; }
            public Compressratio compressratio { get; set; }
            public Createtxg createtxg { get; set; }
            public Creation creation { get; set; }
            public DeferDestroy defer_destroy { get; set; }
            public Encryptionroot encryptionroot { get; set; }
            public Guid guid { get; set; }
            public Inconsistent inconsistent { get; set; }
            public Ivsetguid ivsetguid { get; set; }
            public Keyguid keyguid { get; set; }
            public Keystatus keystatus { get; set; }
            public Logicalreferenced logicalreferenced { get; set; }
            public Name name { get; set; }
            public Numclones numclones { get; set; }
            public Objsetid objsetid { get; set; }
            public RedactSnaps redact_snaps { get; set; }
            public Redacted redacted { get; set; }
            public Refcompressratio refcompressratio { get; set; }
            public Referenced referenced { get; set; }
            public Remaptxg remaptxg { get; set; }
            public Type type { get; set; }
            public Unique unique { get; set; }
            public Used used { get; set; }
            public Useraccounting useraccounting { get; set; }
            public Userrefs userrefs { get; set; }
            public Written written { get; set; }
            public Acltype acltype { get; set; }
            public Casesensitivity casesensitivity { get; set; }
            public Context context { get; set; }
            public Defcontext defcontext { get; set; }
            public Devices devices { get; set; }
            public Encryption encryption { get; set; }
            public Exec exec { get; set; }
            public Fscontext fscontext { get; set; }
            public Mlslabel mlslabel { get; set; }
            public Nbmand nbmand { get; set; }
            public Normalization normalization { get; set; }
            public Primarycache primarycache { get; set; }
            public Rootcontext rootcontext { get; set; }
            public Secondarycache secondarycache { get; set; }
            public Setuid setuid { get; set; }
            public Utf8only utf8only { get; set; }
            public Version version { get; set; }
            public Volsize volsize { get; set; }
            public Xattr xattr { get; set; }

            [JsonProperty("org.freenas:description")]
            public OrgFreenasDescription orgfreenasdescription { get; set; }

            [JsonProperty("org.truenas:managedby")]
            public OrgTruenasManagedby orgtruenasmanagedby { get; set; }

            [JsonProperty("zectl:keep")]
            public ZectlKeep zectlkeep { get; set; }

            [JsonProperty("truenas:kernel_version")]
            public TruenasKernelVersion truenaskernel_version { get; set; }

            [JsonProperty("org.zectl:bootloader")]
            public OrgZectlBootloader orgzectlbootloader { get; set; }
        }

        public class Redacted
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class RedactSnaps
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Refcompressratio
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Referenced
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Remaptxg
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }


        public class Rootcontext
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Secondarycache
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Setuid
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class TruenasKernelVersion
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        public class Type
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Unique
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Used
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Useraccounting
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Userrefs
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Utf8only
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Version
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Volsize
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Written
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class Xattr
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
        }

        public class ZectlKeep
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        #endregion
    }

 


}
