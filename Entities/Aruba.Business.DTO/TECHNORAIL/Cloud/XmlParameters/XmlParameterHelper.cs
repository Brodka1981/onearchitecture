using System.Collections.Generic;
using System.Xml.Serialization;

namespace Aruba.Business.DTO.TECHNORAIL.Cloud.XmlParameters
{
    public static class XmlParameterHelper
    {
        public static CheckCreateTryAndBuyCloudCouponParameter ToXMLParameter(this CheckCreateTryAndBuyCloudCoupon checkCreateTryAndByuCloudCoupon)
        {
            return new CheckCreateTryAndBuyCloudCouponParameter
            {
                ST = checkCreateTryAndByuCloudCoupon.SendTo,
                RD = checkCreateTryAndByuCloudCoupon.RequestDate,
                RI = checkCreateTryAndByuCloudCoupon.RequestIndex,
                RC = checkCreateTryAndByuCloudCoupon.ResultCode,
                TI = checkCreateTryAndByuCloudCoupon.TaxId
            };
        }


        public static CheckCreateTryAndBuyCloudCoupon ToTryAndBuyCloudCoupon(this CheckCreateTryAndBuyCloudCouponParameter checkCreateTryAndBuyCloudCouponParameter)
        {
            return new CheckCreateTryAndBuyCloudCoupon
            {
                SendTo = checkCreateTryAndBuyCloudCouponParameter.ST,
                RequestDate = checkCreateTryAndBuyCloudCouponParameter.RD,
                RequestIndex = checkCreateTryAndBuyCloudCouponParameter.RI,
                ResultCode = checkCreateTryAndBuyCloudCouponParameter.RC,
                TaxId = checkCreateTryAndBuyCloudCouponParameter.TI
            };
        }


        public static CloudCouponRequestHistory ToCloudCouponRequestHistory(this CloudCouponRequestHistoryParameter cloudCouponRequestHistoryParameter)
        {
            return new CloudCouponRequestHistory
            {
                RequestDate = cloudCouponRequestHistoryParameter.RD,
                RootCompanyPrefixCode = cloudCouponRequestHistoryParameter.RCPC,
                Applicant = cloudCouponRequestHistoryParameter.AP,
                VatNumberTaxID = cloudCouponRequestHistoryParameter.VNTI,
                MobileNumber = cloudCouponRequestHistoryParameter.MN,
                EmailAddress = cloudCouponRequestHistoryParameter.EA,
                VoucherCode = cloudCouponRequestHistoryParameter.VC,
                Operator = cloudCouponRequestHistoryParameter.OP,
                VoucherSent = cloudCouponRequestHistoryParameter.VS,
                ResultMessage = cloudCouponRequestHistoryParameter.RM
            };
        }

        public static CloudCouponRequestHistoryParameter ToCloudCouponRequestHistoryParameter(this CloudCouponRequestHistory cloudCouponRequestHistory)
        {
            return new CloudCouponRequestHistoryParameter
            {
                RD = cloudCouponRequestHistory.RequestDate,
                RCPC = cloudCouponRequestHistory.RootCompanyPrefixCode,
                AP = cloudCouponRequestHistory.Applicant,
                VNTI = cloudCouponRequestHistory.VatNumberTaxID,
                MN = cloudCouponRequestHistory.MobileNumber,
                EA = cloudCouponRequestHistory.EmailAddress,
                VC = cloudCouponRequestHistory.VoucherCode,
                OP = cloudCouponRequestHistory.Operator,
                VS = cloudCouponRequestHistory.VoucherSent,
                RM = cloudCouponRequestHistory.ResultMessage
            };
        }
    }

    public class ParametersCollectionIncomingRequests : XMLParametersCollectionBase<CheckCreateTryAndBuyCloudCouponParameter>
    {
    }

    public class ParametersCollectionCloudCouponRequest : XMLParametersCollectionBase<CloudCouponRequestHistoryParameter>
    {
    }

    public abstract class XMLParametersCollectionBase<T> where T : class
    {
        public List<T> Items { get; set; }

        public string ToXml()
        {
            if (Items == null)
                Items = new List<T>();

            return XMLHelper.ToXml(this);
        }
    }

    public static class XMLHelper
    {
        public static string ToXml(object source)
        {
            using (var stream = new System.IO.StringWriter())
            {
                var serializer = new XmlSerializer(source.GetType());
                serializer.Serialize(stream, source);
                return stream.ToString();
            }
        }

        public static T ParseXml<T>(string xml) where T : class
        {
            using (var stream = new System.IO.StringReader(xml))
            {
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(stream);
            }
        }
    }
}
