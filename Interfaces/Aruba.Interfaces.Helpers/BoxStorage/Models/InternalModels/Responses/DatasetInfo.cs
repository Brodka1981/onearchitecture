using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class DatasetInfo
    {
        public string id { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public string pool { get; set; }
        public bool encrypted { get; set; }
        public object encryption_root { get; set; }
        public bool key_loaded { get; set; }
        public List<DatasetInfo> children { get; set; }
        public Managedby managedby { get; set; }
        public Deduplication deduplication { get; set; }
        public string mountpoint { get; set; }
        public Aclmode aclmode { get; set; }
        public Acltype acltype { get; set; }
        public Xattr xattr { get; set; }
        public Atime atime { get; set; }
        public Casesensitivity casesensitivity { get; set; }
        public Checksum checksum { get; set; }
        public Exec exec { get; set; }
        public Sync sync { get; set; }
        public Compression compression { get; set; }
        public Compressratio compressratio { get; set; }
        public Origin origin { get; set; }
        public Quota quota { get; set; }
        public Refquota refquota { get; set; }
        public Reservation reservation { get; set; }
        public Refreservation refreservation { get; set; }
        public Copies copies { get; set; }
        public Snapdir snapdir { get; set; }
        public Readonly @readonly { get; set; }
        public Recordsize recordsize { get; set; }
        public KeyFormat key_format { get; set; }
        public EncryptionAlgorithm encryption_algorithm { get; set; }
        public Used used { get; set; }
        public Usedbychildren usedbychildren { get; set; }
        public Usedbydataset usedbydataset { get; set; }
        public Usedbyrefreservation usedbyrefreservation { get; set; }
        public Usedbysnapshots usedbysnapshots { get; set; }
        public Available available { get; set; }
        public SpecialSmallBlockSize special_small_block_size { get; set; }
        public Pbkdf2iters pbkdf2iters { get; set; }
        public Creation creation { get; set; }
        public Snapdev snapdev { get; set; }
        public UserProperties user_properties { get; set; }
        public bool locked { get; set; }

        public class Aclmode
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public string source_info { get; set; }
        }

        public class Acltype
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Atime
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public string source_info { get; set; }
        }

        public class Available
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Casesensitivity
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Checksum
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Compression
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public string source_info { get; set; }
        }

        public class Compressratio
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Copies
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Creation
        {
            public Parsed parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Deduplication
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class EncryptionAlgorithm
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public object value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Exec
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class KeyFormat
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public object value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Managedby
        {
            public string value { get; set; }
            public string rawvalue { get; set; }
            public string source { get; set; }
            public string parsed { get; set; }
        }

        public class Origin
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Parsed
        {
            [JsonProperty("$date")]
            public long date { get; set; }
        }

        public class Pbkdf2iters
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Quota
        {
            public long? parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Readonly
        {
            public bool parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Recordsize
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Refquota
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public object value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Refreservation
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public object value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Reservation
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public object value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Snapdev
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Snapdir
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }

            public Snapdir() { }
        }

        public class SpecialSmallBlockSize
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Sync
        {
            public string parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Used
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Usedbychildren
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Usedbydataset
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Usedbyrefreservation
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class Usedbysnapshots
        {
            public long parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }

        public class UserProperties
        {
        }

        public class Xattr
        {
            public object parsed { get; set; }
            public string rawvalue { get; set; }
            public string value { get; set; }
            public string source { get; set; }
            public object source_info { get; set; }
        }


        public DatasetInfo() { }
    }
}
