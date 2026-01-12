using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MigrationKitGetListsResponse
    {
        public int CurrentPage { get; set; }
        public int TotalLists { get; set; }
        public List<MigrationKitGetListResponse> Lists { get; set; }
    }
}
