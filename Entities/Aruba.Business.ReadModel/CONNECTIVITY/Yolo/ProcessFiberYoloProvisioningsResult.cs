using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberYoloProvisioningsResult
    {
        public List<string> NewProvisionings { get; set; }
        public string NewProvisioningsState { get; set; }
        public Dictionary<string, List<string>> Requests { get; set; }
        public Dictionary<string, List<string>> Results { get; set; }
        public List<string> ResultNotifications { get; set; }
    }
}