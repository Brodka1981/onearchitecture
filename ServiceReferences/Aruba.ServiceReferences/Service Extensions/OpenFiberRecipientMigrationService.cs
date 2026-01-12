using System;
using System.Xml.Serialization;

namespace Aruba.ServiceReferences.OpenFiberRecipientMigrationService
{
    public partial class Rec_StatusUpdateMig_Req_Type
    {
        [XmlElement(Order = 13)]
        public string ORARIO_APPUNTAMENTO
        {
            // this property must be of type "string" because OpenFiber requires time formatted as "HH:mm:ss" (or optionally as "HH:mm:ss.fffffff")
            // while XmlSerializer used by WCF client formats time as "HH:mm:ss.fffffffzzzzzz" and there's no way to change it...

            // if you get compilation error after updating the OpenFiberRecipientMigrationService reference, then just go to Reference.cs for this service
            // and remove the ORARIO_APPUNTAMENTO property that was auto-generated on Rec_StatusUpdateMig_Req_Type
            // also make sure that XmlElement attribute set on this property has Order value set to exactly the same value as XmlElement that was set on the auto-generated property

            get
            {
                return oRARIO_APPUNTAMENTOField.ToString("HH:mm:ss");
            }

            set
            {
                // don't remove this empty setter as it's needed for XmlSerializer to correctly serialize this property
            }
        }

        [XmlIgnore]
        public TimeSpan ORARIO_APPUNTAMENTOValue
        {
            get
            {
                return oRARIO_APPUNTAMENTOField.TimeOfDay;
            }

            set
            {
                oRARIO_APPUNTAMENTOField = DateTime.MinValue.Add(value);
            }
        }
    }

    public partial class Rec_RescheduleMig_Req_Type
    {
        [XmlElement(Order = 6)]
        public string ORARIO_APPUNTAMENTO
        {
            // this property must be of type "string" because OpenFiber requires time formatted as "HH:mm:ss" (or optionally as "HH:mm:ss.fffffff")
            // while XmlSerializer used by WCF client formats time as "HH:mm:ss.fffffffzzzzzz" and there's no way to change it...

            // if you get compilation error after updating the OpenFiberRecipientMigrationService reference, then just go to Reference.cs for this service
            // and remove the ORARIO_APPUNTAMENTO property that was auto-generated on Rec_RescheduleMig_Req_Type
            // also make sure that XmlElement attribute set on this property has Order value set to exactly the same value as XmlElement that was set on the auto-generated property

            get
            {
                return oRARIO_APPUNTAMENTOField.ToString("HH:mm:ss");
            }

            set
            {
                // don't remove this empty setter as it's needed for XmlSerializer to correctly serialize this property
            }
        }

        [XmlIgnore]
        public TimeSpan ORARIO_APPUNTAMENTOValue
        {
            get
            {
                return oRARIO_APPUNTAMENTOField.TimeOfDay;
            }

            set
            {
                oRARIO_APPUNTAMENTOField = DateTime.MinValue.Add(value);
            }
        }
    }
}