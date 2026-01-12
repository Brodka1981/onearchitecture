using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using System.Collections.Generic;

namespace Aruba.Interfaces.Connectivity.MessageNet
{

    internal class MockedUserInfo
    {
        public MNUserInfoResult UserInfo { get; set; }

        public List<MNUriFlat> UriFlats { get; set; }

        public MNPortabilityInfoResult PortabilityInfo { get; set; }

        public List<MNPortabilityDocumentInfo> PortabilityDocuments { get; set; }

        public string RawReports { get; set; }

        public string MigrationCode { get; set; }
    }

}
