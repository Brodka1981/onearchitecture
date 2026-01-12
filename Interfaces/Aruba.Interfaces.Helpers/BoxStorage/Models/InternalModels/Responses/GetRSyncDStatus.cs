using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Responses
{
    internal class GetRSyncDStatus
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

        public GetRSyncDStatus() { }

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
            public RsyncConfig rsyncConfig { get; set; }
            public List<RsyncModule> rsyncModules { get; set; }
            public RsyncNetwork rsyncNetwork { get; set; }
        }

        public class Dependency
        {
            public string name { get; set; }
            public string version { get; set; }
            public string repository { get; set; }
            public bool enabled { get; set; }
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

        public class RsyncConfig
        {
            public List<object> auxParams { get; set; }
            public int maxConnections { get; set; }
        }

        public class RsyncModule
        {
            public string accessMode { get; set; }
            public List<object> auxParams { get; set; }
            public string comment { get; set; }
            public bool enabled { get; set; }
            public int gid { get; set; }
            public string hostPath { get; set; }
            public List<object> hostsAllow { get; set; }
            public List<object> hostsDeny { get; set; }
            public int maxConnections { get; set; }
            public string name { get; set; }
            public int uid { get; set; }
        }

        public class RsyncNetwork
        {
            public bool hostNetwork { get; set; }
            public int rsyncPort { get; set; }
        }

        public class UpgradeMetadata
        {
        }

        public class UsedPort
        {
            public int port { get; set; }
            public string protocol { get; set; }
        }


    }


}
