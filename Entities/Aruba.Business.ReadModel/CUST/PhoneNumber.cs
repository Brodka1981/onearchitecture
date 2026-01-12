using System.Linq;

namespace Aruba.Business.ReadModel
{
    public class PhoneNumber
    {
        public string Prefix { get; set; }
        public string Number { get; set; }

        public override string ToString()
        {
            return
                (Number == null || Number.All(char.IsWhiteSpace)) ? null :
                string.Concat(Prefix, Number);
        }

        public static PhoneNumber GetPhoneNumberFromString(string phoneNumber)
        {
            if (!string.IsNullOrEmpty(phoneNumber))
            {
                var phoneNumberResult = new PhoneNumber();
                var phoneNumberSplitted = phoneNumber.Trim().Split(' ');
                if (phoneNumberSplitted.Length == 2)
                {
                    phoneNumberResult.Prefix = phoneNumberSplitted[0];
                    if (!string.IsNullOrEmpty(phoneNumberSplitted[1]))
                        phoneNumberSplitted[1] = phoneNumberSplitted[1].Replace(" ", "");
                    phoneNumberResult.Number = phoneNumberSplitted[1];
                }
                else
                {
                    if (!string.IsNullOrEmpty(phoneNumber))
                        phoneNumber = phoneNumber.Replace(" ", "");
                    phoneNumberResult.Number = phoneNumber;
                }

                return phoneNumberResult;
            }
            else
            {
                return null;
            }
            
        }
    }
}
