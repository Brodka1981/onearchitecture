using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class RestoreDataDisconoscimentoResponse
    {
        public bool RestoredData { get; set; }
        public bool InsertInRegistry { get; set; }
        public bool PassChanged { get; set; }
        public bool ResetPassMailSent { get; set; }
        public bool InvalidateKeycloakSessions { get; set; }

        public string RestoredDataError { get; set; }
        public string InsertInRegistryError { get; set; }
        public string PassChangedError { get; set; }
        public string ResetPassMailSentError { get; set; }
        public string InvalidateKeycloakSessionsError { get; set; }
    }
}
