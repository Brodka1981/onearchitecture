using System.Linq;

namespace Aruba.WebApi.Connectivity.Helpers
{
    public class PhoneNumberHelper
    {
        public static bool IsValid(string phoneNumber)
        {
            string normalizedPhoneNumber = string.Format("+{0}", string.Join("", phoneNumber.Where(character => char.IsDigit(character))));

            return phoneNumber == normalizedPhoneNumber;
        }
    }
}