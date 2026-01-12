namespace Aruba.Business.DTO
{
    public partial class PhoneNumber
    {
        private string prefix;
        private string number;

        public string Prefix
        {
            get { return prefix.RemoveWhitespacesSmart(); }
            set { prefix = value; }
        }

        public string Number
        {
            get { return number.RemoveWhitespacesSmart(); }
            set { number = value; }
        }

        public override string ToString()
        {
            return ToStringEx(false);
        }

        public string ToStringEx(bool split)
        {
            //return string.IsNullOrWhiteSpace(Number) ? null : string.Concat(Prefix, (split ? " " : "") + Number);
            return string.IsNullOrEmpty(Number) ? null : string.Concat(Prefix, (split ? " " : "") + Number);
        }
    }
}
