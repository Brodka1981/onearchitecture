using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class BlacklistFpsResult
    {
        public List<BlacklistBatch> Batches { get; set; }
    }

    public class BlacklistBatch
    {
        public List<object> RemovedFromBlacklist { get; set; }

        public List<object> InsertedInBlacklist { get; set; }
    }
}
