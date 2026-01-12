using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.Notifications.Model.DTO;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    public class NotificationEventParametersCollection : XMLParametersCollectionBase<NotificationEventParameter>
    {

    }

    public class NotificationEventParameter
    {
        public long NotificationEventID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public int ParameterTypeID { get; set; }
        public bool ToObfuscate { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
    }
}
