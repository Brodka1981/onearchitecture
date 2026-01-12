using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{

    internal class GetWebdavStatus
    {
        public string name { get; set; }
        public Info info { get; set; }
        public Config config { get; set; }
        public int version { get; set; }
        public string @namespace { get; set; }
        public ChartMetadata chart_metadata { get; set; }
        public string id { get; set; }
        public string catalog { get; set; }
        public string catalog_train { get; set; }
        public string path { get; set; }
        public string dataset { get; set; }
        public string status { get; set; }
        public List<UsedPort> used_ports { get; set; }
        public PodStatus pod_status { get; set; }
        public bool update_available { get; set; }
        public string human_version { get; set; }
        public string human_latest_version { get; set; }
        public bool container_images_update_available { get; set; }
        public Portals portals { get; set; }

        public GetWebdavStatus() { }

        public class _1
        {
            public bool CA_type_existing { get; set; }
            public bool CA_type_intermediate { get; set; }
            public bool CA_type_internal { get; set; }
            public object CSR { get; set; }
            public string DN { get; set; }
            public bool can_be_revoked { get; set; }
            public string cert_type { get; set; }
            public bool cert_type_CSR { get; set; }
            public bool cert_type_existing { get; set; }
            public bool cert_type_internal { get; set; }
            public string certificate { get; set; }
            public string certificate_path { get; set; }
            public bool chain { get; set; }
            public List<string> chain_list { get; set; }
            public string city { get; set; }
            public string common { get; set; }
            public string country { get; set; }
            public string csr_path { get; set; }
            public string digest_algorithm { get; set; }
            public string email { get; set; }
            public bool expired { get; set; }
            public Extensions extensions { get; set; }
            public string fingerprint { get; set; }
            public string from { get; set; }
            public int id { get; set; }
            public string @internal { get; set; }
            public string issuer { get; set; }
            public int key_length { get; set; }
            public string key_type { get; set; }
            public int lifetime { get; set; }
            public string name { get; set; }
            public string organization { get; set; }
            public object organizational_unit { get; set; }
            public bool parsed { get; set; }
            public string publickey { get; set; }
            public string publickey_path { get; set; }
            public bool revoked { get; set; }
            public object revoked_date { get; set; }
            public string root_path { get; set; }
            public List<string> san { get; set; }
            public int serial { get; set; }
            public object signedby { get; set; }
            public string state { get; set; }
            public long subject_name_hash { get; set; }
            public int type { get; set; }
            public string until { get; set; }
        }

        public class Annotations
        {
            public string title { get; set; }
        }

        public class ChartMetadata
        {
            public string name { get; set; }
            public string home { get; set; }
            public List<string> sources { get; set; }
            public string version { get; set; }
            public string description { get; set; }
            public List<string> keywords { get; set; }
            public List<Maintainer> maintainers { get; set; }
            public string icon { get; set; }
            public string apiVersion { get; set; }
            public string appVersion { get; set; }
            public Annotations annotations { get; set; }
            public string kubeVersion { get; set; }
            public List<Dependency> dependencies { get; set; }
            public string type { get; set; }
            public string latest_chart_version { get; set; }
        }

        public class Config
        {
            public Global global { get; set; }
            public Image image { get; set; }
            public IxCertificateAuthorities ixCertificateAuthorities { get; set; }
            public IxCertificates ixCertificates { get; set; }
            public IxChartContext ixChartContext { get; set; }
            public List<object> ixExternalInterfacesConfiguration { get; set; }
            public List<object> ixExternalInterfacesConfigurationNames { get; set; }
            public List<object> ixVolumes { get; set; }
            public string release_name { get; set; }
            public Resources resources { get; set; }
            public WebdavConfig webdavConfig { get; set; }
            public WebdavNetwork webdavNetwork { get; set; }
            public WebdavRunAs webdavRunAs { get; set; }
            public WebdavStorage webdavStorage { get; set; }
        }

        public class Dependency
        {
            public string name { get; set; }
            public string version { get; set; }
            public string repository { get; set; }
            public bool enabled { get; set; }
        }

        public class Extensions
        {
            public string ExtendedKeyUsage { get; set; }
            public string SubjectAltName { get; set; }
        }

        public class Global
        {
            public IxChartContext ixChartContext { get; set; }
        }

        public class Image
        {
            public string pullPolicy { get; set; }
            public string repository { get; set; }
            public string tag { get; set; }
        }

        public class Info
        {
            public string first_deployed { get; set; }
            public string last_deployed { get; set; }
            public string deleted { get; set; }
            public string description { get; set; }
            public string status { get; set; }
            public string notes { get; set; }
        }

        public class IxCertificateAuthorities
        {
        }

        public class IxCertificates
        {
            [JsonProperty("1")]
            public _1 _1 { get; set; }
        }

        public class IxChartContext
        {
            public bool isInstall { get; set; }
            public bool isUpdate { get; set; }
            public bool isUpgrade { get; set; }
            public KubernetesConfig kubernetes_config { get; set; }
            public string operation { get; set; }
            public string storageClassName { get; set; }
            public UpgradeMetadata upgradeMetadata { get; set; }
        }

        public class KubernetesConfig
        {
            public string cluster_cidr { get; set; }
            public string cluster_dns_ip { get; set; }
            public string service_cidr { get; set; }
        }

        public class Limits
        {
            public string cpu { get; set; }
            public string memory { get; set; }
        }

        public class Maintainer
        {
            public string name { get; set; }
            public string email { get; set; }
            public string url { get; set; }
        }

        public class PodStatus
        {
            public int desired { get; set; }
            public int available { get; set; }
        }

        public class Portals
        {
        }

        public class Resources
        {
            public Limits limits { get; set; }
        }

        public class Share
        {
            public string description { get; set; }
            public bool enabled { get; set; }
            public bool fixPermissions { get; set; }
            public string hostPath { get; set; }
            public string name { get; set; }
            public bool readOnly { get; set; }
        }

        public class UpgradeMetadata
        {
        }

        public class UsedPort
        {
            public int port { get; set; }
            public string protocol { get; set; }
        }

        public class WebdavConfig
        {
            public List<object> additionalEnvs { get; set; }
            public string authType { get; set; }
            public string password { get; set; }
            public string username { get; set; }
        }

        public class WebdavNetwork
        {
            public int certificateID { get; set; }
            public bool hostNetwork { get; set; }
            public bool http { get; set; }
            public int httpPort { get; set; }
            public bool https { get; set; }
            public int httpsPort { get; set; }
        }

        public class WebdavRunAs
        {
            public int group { get; set; }
            public int user { get; set; }
        }

        public class WebdavStorage
        {
            public List<Share> shares { get; set; }
        }
    }

}
