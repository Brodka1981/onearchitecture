
namespace Aruba.Business.ReadModel.REDIRECT
{
    public class DomainRedirection
    {
        public int DomainID { get; set; }
        public string DomainName { get; set; }
        public string DestinationUrl { get; set; }
        /// <summary>
        /// Suspended (intended as a bit, 1 or 0)
        /// </summary>
        public int Status { get; set; }
        public bool Mask { get; set; }
        /// <summary>
        /// String type (NULL, Default, Policy, Sequestro, Spam)
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// Domain prefix (like www. or lnx. or win.)
        /// </summary>
        public string Prefix { get; set; }
        /// <summary>
        /// Protocol Type (http or https)
        /// </summary>
        public string Protocol { get; set; }
        /// <summary>
        /// Redirect Type (can be 301, 302 or iframe)
        /// </summary>
        public string RedirectType { get; set; }
    }
}
